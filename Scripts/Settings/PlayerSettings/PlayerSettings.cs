using UnityEngine;

namespace ProjectFiles.Scripts.Settings.PlayerSettings
{
    [CreateAssetMenu(menuName = "Player settings")]
    public class PlayerSettings:ScriptableObject
    {
        [SerializeField] private float grabDistance,throwForce,moveSpeed;
        public float GrabDistance { get { return grabDistance; } }
        public float ThrowForce { get { return throwForce; } }
        public float MoveSpeed { get { return moveSpeed; } }
    }
}