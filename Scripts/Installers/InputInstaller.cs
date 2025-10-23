using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Installers
{
    public class InputInstaller:MonoInstaller,IInputManager
    {
        public bool Grab { get;private set; }
        public float ForwardDirection { get; private set; }
        public float SideDirection { get;private set; }
        public Vector2 MouseAxis { get;private set; }
        public void SetDirection(float forwardDirection, float sideDirection)
        {
            ForwardDirection = forwardDirection;
            SideDirection = sideDirection;
        }
        public void SetMouseAxis(float mouseXAxis, float mouseYAxis)
        {
            MouseAxis = new Vector2(mouseXAxis, mouseYAxis);
        }
        public void SetGrab(bool grab)
        {
            Grab = grab;
        }
        public override void InstallBindings()
        {
            Container.Bind<IInputManager>().To<InputInstaller>().FromComponentInNewPrefab(this).AsSingle();
        }
    }
}