using ProjectFiles.Scripts.Core;
using ProjectFiles.Scripts.Services;
using ProjectFiles.Scripts.Settings.PlayerSettings;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Mono
{
    [RequireComponent(typeof(CharacterController))]
    public class Player:MonoBehaviour,IPlayer
    {
        [SerializeField] private Transform grabTransform;
        [SerializeField] private PlayerSettings playerSettings;
        [Inject] private IColliderCacheData<IItem> _itemColliderCache;
        [Inject] private IInputManager _inputManager;
        private GameCoreLibrary.PlayerInteractor _playerInteractor;
        private GameCoreLibrary.PlayerMoveController _playerMoveController;
        public bool HasEat { get;private set; }
        public IItem GrabbedItem { get;private set; }
        public PlayerSettings Settings { get;private set; }
        public Transform PlayerTransform { get; private set; }
        public CharacterController PlayerCharacterController { get;private set; }
        public Transform GrabTransform { get;private set; }
        public void GrabItem(IItem item)
        {
            HasEat = true;
            GrabbedItem = item;
        }

        public void ThrowItem()
        {
            if (GrabbedItem != null)
            {
                GrabbedItem.ItemBody.AddForce(GrabTransform.forward * Settings.ThrowForce,ForceMode.Impulse);
                GrabbedItem = null;
                HasEat = false;
            }
        }

        public void Tick()
        {
            _playerInteractor.GrabItem(_inputManager.Grab);
            _playerMoveController.OnMove();
        }

        public void Init()
        {
            PlayerTransform = transform;
            GrabTransform = grabTransform;
            Settings = playerSettings;
            PlayerCharacterController = GetComponent<CharacterController>();
            _playerInteractor = new GameCoreLibrary.PlayerInteractor(this, _itemColliderCache);
            _playerMoveController = new GameCoreLibrary.PlayerMoveController(this, _inputManager);
        }

        private void Awake()
        {
            Init();
        }

        private void Update()
        {
            Tick();
        }
    }
}