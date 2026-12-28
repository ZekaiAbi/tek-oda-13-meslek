using System;
using UnityEngine;

namespace TekKapi
{
    /// <summary>Odanın 11 durumu. Her nesne hangi durumlar arasında göründüğünü söyler; kamera hiç değişmez.</summary>
    public class RoomStages : MonoBehaviour
    {
        public const int First = 1;
        public const int Last = 11;

        [Serializable]
        private struct StageObject
        {
            public GameObject target;
            [Range(First, Last)] public int from;
            [Range(First, Last)] public int to;
        }

        [SerializeField, Range(First, Last)] private int stage = Last;
        [SerializeField] private StageObject[] objects;

        [Header("Duruma göre değişen davranış")]
        [SerializeField] private PlayerMover player;
        [SerializeField] private PlayerBody playerBody;
        [SerializeField] private Door door;
        [Tooltip("O7 ve sonrasında kapı ne kadar ağır hissettirsin?")]
        [SerializeField] private DoorFeel animatedDoorFeel = DoorFeel.Heavy;
        [SerializeField] private Transform key;
        [SerializeField] private Vector3 keyOnFloor;
        [SerializeField] private Vector3 keyOnLedge;

        [Header("Ortam ışığı")]
        [SerializeField] private int artStage = 6;
        [SerializeField] private Color grayAmbient = Color.gray;
        [SerializeField] private Color artAmbient = Color.gray;

        public int Stage => stage;

        private void Awake() => Apply(stage);

        public void Apply(int newStage)
        {
            stage = Mathf.Clamp(newStage, First, Last);
            foreach (StageObject item in objects)
                item.target.SetActive(stage >= item.from && stage <= item.to);

            door.HasRule = stage >= 2;
            key.position = stage >= 3 ? keyOnLedge : keyOnFloor;
            player.IsForgiving = stage >= 4;
            door.Feel = stage >= 7 ? animatedDoorFeel : DoorFeel.Light;
            playerBody.IsAlive = stage >= 7;
            RenderSettings.ambientLight = stage >= artStage ? artAmbient : grayAmbient;
        }
    }
}
