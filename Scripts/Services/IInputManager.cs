using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IInputManager
    {
        bool Grab { get; }
        float ForwardDirection { get; }
        float SideDirection { get; }
        Vector2 MouseAxis { get; }
        void SetDirection(float forwardDirection, float sideDirection);
        void SetMouseAxis(float mouseXAxis, float mouseYAxis);
        void SetGrab(bool grab);
    }
}