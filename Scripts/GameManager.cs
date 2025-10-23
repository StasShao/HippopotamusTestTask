using System.Collections;
using ProjectFiles.Scripts.Base;
using ProjectFiles.Scripts.Core;
using ProjectFiles.Scripts.Installers;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts
{
    public class GameManager:MonoBehaviour
    {
        private GameCoreLibrary.HippoLookTargetInteractor _hippoLookTargetInteractor;
        private GameCoreLibrary.InputManager _inputManager;
        private GameCoreLibrary.ItemSpawnManager _itemSpawnManager;
        [SerializeField] private HipoBase hipo;
        [SerializeField] private Transform eatSpawnTransform;
        [SerializeField] private float spawnDelay;
        [Inject]private IColliderCacheData<IPlayer> _hippoTargetColliderCacheData;
        [Inject] private IInputManager _input;
        [Inject] private ItemPoolSpawner _itemPoolSpawner;
        private bool _canSpawn;
        private void Awake()
        {
            _inputManager = new GameCoreLibrary.InputManager(_input);
            _hippoLookTargetInteractor = new GameCoreLibrary.HippoLookTargetInteractor(hipo,_hippoTargetColliderCacheData);
            _itemSpawnManager = new GameCoreLibrary.ItemSpawnManager(_itemPoolSpawner, eatSpawnTransform);
            StartCoroutine(ItemSpawnStart());
        }
        private void Update()
        {
            _inputManager.OnPcInputTick();
            _hippoLookTargetInteractor.Tick();
            _canSpawn = _itemSpawnManager.CanSpawn();
        }

        private IEnumerator ItemSpawnDelay()
        {
            yield return new WaitForSeconds(spawnDelay);
            _itemSpawnManager.Spawn();
            StartCoroutine(ItemSpawnStart());
        }

        private IEnumerator ItemSpawnStart()
        {
            yield return new WaitUntil(() => _canSpawn);
            StartCoroutine(ItemSpawnDelay());
        }
    }
}