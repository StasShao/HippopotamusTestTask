using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using Zenject;

namespace ProjectFiles.Scripts.Installers
{
    public class VFXSpawnerInstaller:MonoInstaller
    {
        [SerializeField] private int poolCount;
        [SerializeField] private VisualEffect prefab;
        [SerializeField] private Transform spawnTransform;
        [HideInInspector]
        public List<VisualEffect> Effects = new();
        public override void InstallBindings()
        {
            Container.Bind<VFXSpawnerInstaller>().FromComponentInNewPrefab(this).AsSingle();
            SpawnInstance();
        }
        private void SpawnInstance()
        {
            for (int i = 0; i < poolCount; i++)
            {
                var inst = Container.InstantiatePrefabForComponent<VisualEffect>(prefab, spawnTransform.position,
                    spawnTransform.rotation, null);
                inst.gameObject.SetActive(false);
                Effects.Add(inst);
                Container.BindInstance(inst);
            }
        }
        public VisualEffect TryGetFreeItem()
        {
            foreach (var effect in Effects)
            {
                if (!effect.gameObject.activeInHierarchy)
                {
                    effect.gameObject.SetActive(true);
                    return effect;
                }
            }
            return null;
        }
    }
}