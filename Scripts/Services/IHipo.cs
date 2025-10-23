using System.Collections.Generic;
using ProjectFiles.Scripts.Settings.HipoSettings;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace ProjectFiles.Scripts.Services
{
    public interface IHipo
    {
        List<IHippoMechanic> Mechanics { get; }
        Animator HipoAnimator { get; }
        Transform HipoTransform { get; }
        Transform IkTargetSource { get; }
        RigBuilder Rig { get; }
        HipoSettings Settings { get; }
        void Init();
    }
}