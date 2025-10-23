using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IItem
    {
        GameObject ItemGameObject { get; }
        Rigidbody ItemBody { get; }
        void SetActive(bool active);
        void SetKinematic(bool isKinematic);
        void Init();
    }
}