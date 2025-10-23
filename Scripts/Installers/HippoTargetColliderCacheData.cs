using System.Collections.Generic;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Installers
{
    public class HippoTargetColliderCacheData:MonoInstaller,IColliderCacheData<IPlayer>
    {
        public List<IPlayer> CachedElements { get; private set; } = new();
        public List<Collider> CachedColliders { get;private set; }= new();
        public override void InstallBindings()
        {
            Container.Bind<IColliderCacheData<IPlayer>>().To<HippoTargetColliderCacheData>().FromComponentInNewPrefab(this)
                .AsSingle();
        }
    }
}