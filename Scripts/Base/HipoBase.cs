using System.Collections.Generic;
using ProjectFiles.Scripts.Services;
using ProjectFiles.Scripts.Settings.HipoSettings;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace ProjectFiles.Scripts.Base
{
    [RequireComponent(typeof(RigBuilder),typeof(Animator))]
    public abstract class HipoBase:MonoBehaviour,IHipo
    {
        [SerializeField] private Transform ikTargetSourceTransform;
        [SerializeField] private HipoSettings hipoSettings;
        public List<IHippoMechanic> Mechanics { get; private set; } = new();
        public Animator HipoAnimator { get;private set; }
        public Transform HipoTransform { get; private set; }
        public Transform IkTargetSource { get;private set; }
        public RigBuilder Rig { get;private set; }
        public HipoSettings Settings { get;private set; }
        protected abstract void NextInit();
        public void Init()
        {
            IkTargetSource = ikTargetSourceTransform;
            HipoTransform = transform;
            Settings = hipoSettings;
            Rig = GetComponent<RigBuilder>();
            HipoAnimator = GetComponent<Animator>();
            var mechanics = GetComponentsInChildren<IHippoMechanic>();
            for (int i = 0; i < mechanics.Length; i++)
            {
                var mechanic = mechanics[i];
                mechanic.Init();
                Mechanics.Add(mechanic);
            }
            NextInit();
        }
        
    }
}