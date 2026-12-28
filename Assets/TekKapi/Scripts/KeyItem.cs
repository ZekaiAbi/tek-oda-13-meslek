using System;
using UnityEngine;

namespace TekKapi
{
    /// <summary>Oyuncu değince alınan anahtar.</summary>
    public class KeyItem : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField] private float turnSpeed = 60f;
        [SerializeField] private float bobHeight = 0.06f;

        private Vector3 visualStart;

        public event Action OnTaken;

        private void Awake() => visualStart = visual.localPosition;

        private void Update()
        {
            visual.Rotate(0f, turnSpeed * Time.deltaTime, 0f, Space.World);
            visual.localPosition = visualStart + Vector3.up * (Mathf.Sin(Time.time * 2.4f) * bobHeight);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out PlayerMover player)) return;
            player.TakeKey();
            OnTaken?.Invoke();
            gameObject.SetActive(false);
        }
    }
}
