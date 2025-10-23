using System.Collections.Generic;
using ProjectFiles.Scripts.Base;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Installers
{
    public class ItemPoolSpawner:MonoInstaller
    {
        [SerializeField] private int poolCount;
        [SerializeField] private ItemBase prefab;
        [SerializeField] private Transform spawnTransform;
        [HideInInspector]
        public List<ItemBase> Items = new();
        public override void InstallBindings()
        {
            Container.Bind<ItemPoolSpawner>().FromComponentInNewPrefab(this).AsSingle();
            SpawnInstance();
        }
        private void SpawnInstance()
        {
            for (int i = 0; i < poolCount; i++)
            {
               var inst = Container.InstantiatePrefabForComponent<ItemBase>(prefab, spawnTransform.position,
                    spawnTransform.rotation, null);
               inst.Init();
               inst.ItemGameObject.SetActive(false);
               Items.Add(inst);
               Container.BindInstance(inst);
            }
        }
        public ItemBase TryGetFreeItem()
        {
            foreach (var item in Items)
            {
                if (!item.ItemGameObject.activeInHierarchy)
                {
                    item.ItemGameObject.SetActive(true);
                    return item;
                }
            }
            return null;
        }
    }
}