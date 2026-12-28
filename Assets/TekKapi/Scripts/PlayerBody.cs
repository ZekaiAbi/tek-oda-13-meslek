using UnityEngine;

namespace TekKapi
{
    /// <summary>Karaktere yürürken yaylanma, düşünce ezilme verir. Yalnız görüntüyü oynatır.</summary>
    public class PlayerBody : MonoBehaviour
    {
        [SerializeField] private PlayerMover player;
        [SerializeField] private Transform visual;
        [SerializeField] private float bobHeight = 0.07f;
        [SerializeField] private float leanAngle = 7f;

        private Vector3 startPosition;
        private Vector3 startScale;
        private float phase;
        private float squash;

        public bool IsAlive { get; set; } = true;

        private void Awake()
        {
            startPosition = visual.localPosition;
            startScale = visual.localScale;
        }

        private void OnEnable() => player.OnLanded += Squash;
        private void OnDisable() => player.OnLanded -= Squash;

        private void Squash() => squash = 1f;

        private void LateUpdate()
        {
            if (!IsAlive) return;
            float pace = player.IsGrounded ? player.PlanarSpeed / 3.6f : 0f;
            phase += Time.deltaTime * 13f * pace;
            squash = Mathf.MoveTowards(squash, 0f, Time.deltaTime * 6f);

            float flat = squash * 0.16f;
            visual.localPosition = startPosition + Vector3.up * (Mathf.Abs(Mathf.Sin(phase)) * bobHeight * pace);
            visual.localRotation = Quaternion.Euler(leanAngle * pace, 0f, Mathf.Sin(phase) * 4f * pace);
            visual.localScale = Vector3.Scale(startScale, new Vector3(1f + flat, 1f - flat, 1f + flat));
        }
    }
}
