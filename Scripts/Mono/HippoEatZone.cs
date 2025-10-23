using System;
using ProjectFiles.Scripts.Core;
using ProjectFiles.Scripts.Installers;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace ProjectFiles.Scripts.Mono
{
    [RequireComponent(typeof(AudioSource))]
    public class HippoEatZone:MonoBehaviour,IHippoMechanic
    {
        [Inject] private IColliderCacheData<IItem> _eatColliderCacheData;
        [Inject] private VFXSpawnerInstaller _vfxSpawnerInstaller;
        private GameCoreLibrary.HippoAnimatorInteractor _hippoAnimatorInteractor;
        private AudioSource _audioSource;
        [SerializeField] private AudioClip[] clips;
        private IHipo _hipo;
        private void OnTriggerEnter(Collider other)
        {
            if(_hipo == null)return;
            var cachedColliders = _eatColliderCacheData.CachedColliders;
            var cachedElements = _eatColliderCacheData.CachedElements;
            if(GameCoreLibrary.ColliderCache.TryGetElementCache<IItem>(ref cachedElements,ref cachedColliders,other,out IItem eat))
            {
                var vfx = _vfxSpawnerInstaller.TryGetFreeItem();
                var randomClipIndex = Random.Range(0, clips.Length);
                if (vfx != null)
                {
                    vfx.transform.position = other.transform.position;
                    vfx.transform.rotation = transform.rotation;
                    vfx.Play();
                    _audioSource.clip = clips[randomClipIndex];
                    _audioSource.PlayOneShot(clips[randomClipIndex]);
                }
                _hippoAnimatorInteractor.OnInteractEnter(_hipo.Settings.EatAnimatorTriggerName);
                eat.SetActive(false);
            }
        }
        public void Init()
        {
            _hipo = GetComponentInParent<IHipo>();
            _audioSource = GetComponent<AudioSource>();
            if (_hipo == null)
            {
                throw new SystemException("There is no IHipo on parent");
            }
            _hippoAnimatorInteractor = new GameCoreLibrary.HippoAnimatorInteractor(_hipo);
        }
    }
}