using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TekKapi
{
    /// <summary>Kapının ne kadar ağır hissettirdiği. Model aynı kalır, yalnız zamanlama değişir.</summary>
    public enum DoorFeel { Light, Wood, Heavy }

    /// <summary>Anahtarı olan oyuncuya açılan, bir süre sonra kapanan kapı.</summary>
    public class Door : MonoBehaviour
    {
        [Header("Kural")]
        [SerializeField] private PlayerMover player;
        [SerializeField] private float reach = 2.2f;
        [Tooltip("Kapı kaç saniye açık kalsın?")]
        [SerializeField, Range(0.5f, 8f)] private float openSeconds = 3f;

        [Header("Hareket")]
        [SerializeField] private Transform hinge;
        [SerializeField] private float openAngle = 105f;
        [SerializeField] private float lightDuration = 0.25f;
        [SerializeField] private float woodDuration = 0.75f;
        [SerializeField] private float heavyDuration = 1.7f;
        [SerializeField] private float rattleDuration = 0.4f;
        [Tooltip("Ahşap kapının açılma eğrisi: hemen başlar, yavaşlayarak durur.")]
        [SerializeField] private AnimationCurve woodCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [Tooltip("Ağır kapının açılma eğrisi: geç başlar, hızlanır, hafifçe geri gelir.")]
        [SerializeField] private AnimationCurve heavyCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private bool isBusy;

        public event Action OnRattled;
        public event Action OnOpening;
        public event Action OnClosed;

        public bool HasRule { get; set; } = true;
        public DoorFeel Feel { get; set; }
        public bool IsPlayerNear { get; private set; }
        public float Openness { get; private set; }

        private void Update()
        {
            Vector3 gap = player.transform.position - transform.position;
            gap.y = 0f;
            IsPlayerNear = gap.magnitude <= reach;

            if (!HasRule || isBusy || !IsPlayerNear || !player.HasKey) return;
            if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;
            StartCoroutine(OpenThenClose());
        }

        private IEnumerator OpenThenClose()
        {
            isBusy = true;
            if (Feel == DoorFeel.Heavy) yield return Rattle();

            OnOpening?.Invoke();
            yield return Swing(0f, 1f);
            yield return new WaitForSeconds(openSeconds);

            // Oyuncu eşikteyken kapanıp içinden geçmesin.
            while (IsPlayerInDoorway()) yield return null;
            yield return Swing(1f, 0f);
            OnClosed?.Invoke();
            isBusy = false;
        }

        private IEnumerator Rattle()
        {
            OnRattled?.Invoke();
            for (float time = 0f; time < rattleDuration; time += Time.deltaTime)
            {
                float fade = 1f - time / rattleDuration;
                hinge.localRotation = Quaternion.Euler(0f, Mathf.Sin(time * 48f) * 1.4f * fade, 0f);
                yield return null;
            }
        }

        private IEnumerator Swing(float from, float to)
        {
            float duration = Feel switch
            {
                DoorFeel.Wood => woodDuration,
                DoorFeel.Heavy => heavyDuration,
                _ => lightDuration
            };
            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                float progress = time / duration;
                float eased = Feel switch
                {
                    DoorFeel.Wood => woodCurve.Evaluate(progress),
                    DoorFeel.Heavy => heavyCurve.Evaluate(progress),
                    _ => progress
                };
                // Kapanırken eğrinin taşması kanadı kasanın içine sokmasın.
                SetOpenness(Mathf.Max(0f, Mathf.LerpUnclamped(from, to, eased)));
                yield return null;
            }
            SetOpenness(to);
        }

        private void SetOpenness(float value)
        {
            Openness = value;
            hinge.localRotation = Quaternion.Euler(0f, openAngle * value, 0f);
        }

        private bool IsPlayerInDoorway()
        {
            Vector3 local = transform.InverseTransformPoint(player.transform.position);
            return Mathf.Abs(local.x) < 1.2f && Mathf.Abs(local.z) < 1.8f;
        }
    }
}
