using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Base
{
    [RequireComponent(typeof(Rigidbody))]
    public class ItemBase:MonoBehaviour,IItem
    {
        public GameObject ItemGameObject { get; private set; }
        public Rigidbody ItemBody { get;private set; }

        public void SetActive(bool active)
        {
            if (!active)
            {
                ItemGameObject.SetActive(false);
            }
        }
        public void SetKinematic(bool isKinematic)
        {
            ItemBody.isKinematic = isKinematic;
        }

        public void Init()
        {
            ItemGameObject = gameObject;
            ItemBody = GetComponent<Rigidbody>();
        }
    }
}