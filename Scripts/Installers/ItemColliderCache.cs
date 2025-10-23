using System.Collections.Generic;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Installers
{
    public class ItemColliderCache:MonoInstaller,IColliderCacheData<IItem>
    {
        public List<IItem> CachedElements { get; private set; } = new();
        public List<Collider> CachedColliders { get; private set; } = new();
        public override void InstallBindings()
        {
            Container.Bind<IColliderCacheData<IItem>>().To<ItemColliderCache>().FromComponentInNewPrefab(this)
                .AsSingle();
        }
    }
}