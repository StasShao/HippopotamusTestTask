using UnityEngine;

namespace ProjectFiles.Scripts.Settings.HipoSettings
{
    [CreateAssetMenu(menuName = "Hipo settings")]
    public class HipoSettings:ScriptableObject
    {
        [SerializeField] private float distanceToDetect;
        [SerializeField] private string eatAnimatorTriggerName,openMouthAnimatorName;
        public float DistanceToDetect { get { return distanceToDetect; } }
        public string EatAnimatorTriggerName { get { return eatAnimatorTriggerName; } }
        public string OpenMouthAnimatorName { get { return openMouthAnimatorName; } }
    }
}