using UnityEngine;

namespace TekKapi
{
    /// <summary>Odadaki olayları sese çevirir.</summary>
    public class RoomAudio : MonoBehaviour
    {
        [SerializeField] private PlayerMover player;
        [SerializeField] private KeyItem key;
        [SerializeField] private Door door;
        [SerializeField] private AudioSource effects;
        [SerializeField] private AudioSource roomTone;

        [Header("Sesler")]
        [SerializeField] private AudioClip[] steps;
        [SerializeField] private AudioClip jump;
        [SerializeField] private AudioClip land;
        [SerializeField] private AudioClip keyTaken;
        [SerializeField] private AudioClip rattle;
        [SerializeField] private AudioClip creak;
        [SerializeField] private AudioClip slam;

        private int stepIndex;

        private void OnEnable()
        {
            player.OnStep += PlayStep;
            player.OnJumped += PlayJump;
            player.OnLanded += PlayLand;
            key.OnTaken += PlayKey;
            door.OnRattled += PlayRattle;
            door.OnOpening += PlayCreak;
            door.OnClosed += PlaySlam;
            roomTone.Play();
        }

        private void OnDisable()
        {
            player.OnStep -= PlayStep;
            player.OnJumped -= PlayJump;
            player.OnLanded -= PlayLand;
            key.OnTaken -= PlayKey;
            door.OnRattled -= PlayRattle;
            door.OnOpening -= PlayCreak;
            door.OnClosed -= PlaySlam;
            roomTone.Stop();
        }

        private void PlayStep()
        {
            stepIndex = (stepIndex + 1) % steps.Length;
            effects.PlayOneShot(steps[stepIndex], 0.45f);
        }

        private void PlayJump() => effects.PlayOneShot(jump, 0.4f);
        private void PlayLand() => effects.PlayOneShot(land, 0.6f);
        private void PlayKey() => effects.PlayOneShot(keyTaken, 0.7f);
        private void PlayRattle() => effects.PlayOneShot(rattle, 0.8f);
        private void PlayCreak() => effects.PlayOneShot(creak, 0.8f);
        private void PlaySlam() => effects.PlayOneShot(slam, 0.9f);
    }
}
