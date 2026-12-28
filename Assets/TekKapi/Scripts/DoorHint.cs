using UnityEngine;

namespace TekKapi
{
    /// <summary>Kapının üstündeki ipucu: uzun yazı ya da tek simge.</summary>
    public class DoorHint : MonoBehaviour
    {
        [SerializeField] private PlayerMover player;
        [SerializeField] private Door door;
        [SerializeField] private GameObject longText;
        [SerializeField] private GameObject needsKeyIcon;
        [SerializeField] private GameObject pressIcon;

        public bool IsLongText { get; set; }

        private void Update()
        {
            bool isShown = door.Openness < 0.05f;
            longText.SetActive(isShown && IsLongText);
            needsKeyIcon.SetActive(isShown && !IsLongText && !player.HasKey);
            pressIcon.SetActive(isShown && !IsLongText && player.HasKey);
        }
    }
}
