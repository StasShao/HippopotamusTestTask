using ProjectFiles.Scripts.Settings.PlayerSettings;
using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IPlayer
    {
        bool HasEat { get; }
        IItem GrabbedItem { get; }
        PlayerSettings Settings { get; }
        Transform PlayerTransform { get; }
        CharacterController PlayerCharacterController { get; }
        Transform GrabTransform { get; }
        void GrabItem(IItem item);
        void ThrowItem();
        void Tick();
        void Init();
    }
}