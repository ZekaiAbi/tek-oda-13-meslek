using UnityEngine;

namespace TekKapi
{
    /// <summary>Parıltı düzlemini hep kameraya döndürür.</summary>
    [ExecuteAlways]
    public class FaceCamera : MonoBehaviour
    {
        private Transform cameraTransform;

        private void OnEnable()
        {
            if (Camera.main != null) cameraTransform = Camera.main.transform;
        }

        private void LateUpdate()
        {
            if (cameraTransform == null) return;
            transform.rotation = cameraTransform.rotation;
        }
    }
}
