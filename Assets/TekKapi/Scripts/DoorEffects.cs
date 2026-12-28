using UnityEngine;

namespace TekKapi
{
    /// <summary>Kapı açıldıkça içeri giren ışık ve eşikten kalkan toz.</summary>
    public class DoorEffects : MonoBehaviour
    {
        [SerializeField] private Door door;
        [SerializeField] private Light doorLight;
        [SerializeField] private ParticleSystem dust;
        [SerializeField] private float lightPower = 14f;

        private void OnEnable() { door.OnRattled += Puff; door.OnClosed += Puff; }
        private void OnDisable() { door.OnRattled -= Puff; door.OnClosed -= Puff; }
        private void Puff() => dust.Play();

        private void Update() => doorLight.intensity = lightPower * Mathf.Clamp01(door.Openness);
    }
}
