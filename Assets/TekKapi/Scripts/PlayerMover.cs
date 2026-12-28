using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TekKapi
{
    /// <summary>Oyuncuyu yürütür ve zıplatır. Kenar toleransı oyuncunun niyetini affeder.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMover : MonoBehaviour
    {
        [Header("Hareket")]
        [SerializeField] private float moveSpeed = 3.6f;
        [SerializeField] private float jumpHeight = 1.35f;
        [SerializeField] private float gravity = 20f;
        [SerializeField] private float stepDistance = 0.75f;

        [Header("Kenar toleransı")]
        [Tooltip("Kenardan düştükten sonra zıplamanın hâlâ sayıldığı süre (sn).")]
        [SerializeField, Range(0f, 0.3f)] private float edgeGrace = 0.12f;
        [Tooltip("Yere değmeden basılan zıplamanın saklandığı süre (sn).")]
        [SerializeField, Range(0f, 0.3f)] private float jumpMemory = 0.12f;

        private CharacterController body;
        private float verticalSpeed;
        private float lastGroundedTime = -10f;
        private float lastJumpPressTime = -10f;
        private float walkedDistance;
        private bool wasGrounded = true;
        private Vector3 startPosition;

        public event Action OnStep;
        public event Action OnJumped;
        public event Action OnLanded;

        public bool HasKey { get; private set; }
        public bool IsForgiving { get; set; } = true;
        public bool IsGrounded => body.isGrounded;
        public float PlanarSpeed { get; private set; }

        private void Awake()
        {
            body = GetComponent<CharacterController>();
            startPosition = transform.position;
        }

        public void TakeKey() => HasKey = true;

        public void ResetToStart()
        {
            HasKey = false;
            verticalSpeed = 0f;
            body.enabled = false;
            transform.position = startPosition;
            body.enabled = true;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (body.isGrounded) lastGroundedTime = Time.time;
            if (keyboard.spaceKey.wasPressedThisFrame) lastJumpPressTime = Time.time;

            Vector3 direction = ReadDirection(keyboard);
            UpdateVerticalSpeed();
            body.Move((direction * moveSpeed + Vector3.up * verticalSpeed) * Time.deltaTime);
            Turn(direction);
            ReportGroundEvents(direction);
        }

        private static Vector3 ReadDirection(Keyboard keyboard)
        {
            float x = (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed ? 1f : 0f)
                    - (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed ? 1f : 0f);
            float z = (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed ? 1f : 0f)
                    - (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed ? 1f : 0f);
            return Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
        }

        private void UpdateVerticalSpeed()
        {
            float grace = IsForgiving ? edgeGrace : 0f;
            float memory = IsForgiving ? jumpMemory : 0f;
            bool canJump = Time.time - lastGroundedTime <= grace;
            bool wantsJump = Time.time - lastJumpPressTime <= memory;

            if (canJump && wantsJump)
            {
                verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);
                lastGroundedTime = lastJumpPressTime = -10f;
                OnJumped?.Invoke();
                return;
            }

            // Yerdeyken hafifçe bastır: CharacterController yere değdiğini böyle fark eder.
            verticalSpeed = body.isGrounded && verticalSpeed < 0f ? -2f : verticalSpeed - gravity * Time.deltaTime;
        }

        private void Turn(Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.01f) return;
            Quaternion target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, 14f * Time.deltaTime);
        }

        private void ReportGroundEvents(Vector3 direction)
        {
            bool isGrounded = body.isGrounded;
            PlanarSpeed = direction.magnitude * moveSpeed;
            if (isGrounded && !wasGrounded) OnLanded?.Invoke();
            wasGrounded = isGrounded;

            if (!isGrounded) return;
            walkedDistance += PlanarSpeed * Time.deltaTime;
            if (walkedDistance < stepDistance) return;
            walkedDistance = 0f;
            OnStep?.Invoke();
        }
    }
}
