using System.Collections.Generic;
using ProjectFiles.Scripts.Installers;
using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Core
{
   public class GameCoreLibrary
   {
      #region Interactors
      public class HippoLookTargetInteractor
      {
         private readonly IHipo _hipo;
         private readonly IColliderCacheData<IPlayer> _colliderCacheData;

         public HippoLookTargetInteractor(IHipo hipo,IColliderCacheData<IPlayer> colliderCacheData)
         {
            _hipo = hipo;
            _colliderCacheData = colliderCacheData;
            _hipo.Init();
         }
         private bool TryFindTarget(out IPlayer player)
         {
            var others = Physics.OverlapSphere(_hipo.HipoTransform.position, _hipo.Settings.DistanceToDetect);
            var cachedColliders = _colliderCacheData.CachedColliders;
            var cachedElements = _colliderCacheData.CachedElements;
            bool isFind = false;
            IPlayer findedPlayer = null;
            for (int i = 0; i < others.Length; i++)
            {
               var other = others[i];
               if (ColliderCache.TryGetElementCache<IPlayer>(ref cachedElements, ref cachedColliders, other,
                      out IPlayer newPlayer))
               {
                  findedPlayer = newPlayer;
                  isFind = true;
               }
            }
            if (isFind)
            {
               player = findedPlayer;
               return true;
            }
            else
            {
               player = null;
               return false;
            }
           
         }
         public void Tick()
         {
            if (TryFindTarget(out IPlayer player)&&player != null)
            {
               _hipo.Rig.layers[0].rig.weight = 1;
               _hipo.IkTargetSource.position = player.PlayerTransform.position;
               if (player.HasEat)
               {
                  Debug.Log("With Eat");
                  _hipo.HipoAnimator.SetBool(_hipo.Settings.OpenMouthAnimatorName,true);
               }
               else
               {
                  Debug.Log("Without Eat");
                  _hipo.HipoAnimator.SetBool(_hipo.Settings.OpenMouthAnimatorName,false);
               }
            }
            else
            {
               _hipo.Rig.layers[0].rig.weight = 0;
               _hipo.HipoAnimator.SetBool(_hipo.Settings.OpenMouthAnimatorName,false);
            }
         }
      }
      public class HippoAnimatorInteractor
      {
         private readonly IHipo _hipo;

         public HippoAnimatorInteractor(IHipo hipo)
         {
            _hipo = hipo;
         }
         public void OnInteractEnter(string animatorTriggerName)
         {
            _hipo.HipoAnimator.SetTrigger(animatorTriggerName);
         }
      }
      
      public class PlayerInteractor
      {
         private readonly IColliderCacheData<IItem> _itemColliderCache;
         private readonly IPlayer _player;

         public PlayerInteractor(IPlayer player,IColliderCacheData<IItem> itemColliderCache)
         {
            _player = player;
            _itemColliderCache = itemColliderCache;
         }
         private bool TryFindItem(out IItem item)
         {
             var others = Physics.OverlapSphere(_player.GrabTransform.position, _player.Settings.GrabDistance);
            IItem findedItem = null;
            bool isFinded = false;
            for (int i = 0; i < others.Length; i++)
            {
               var other = others[i];
               var cachedColliders = _itemColliderCache.CachedColliders;
               var cachedElements = _itemColliderCache.CachedElements;
               if (ColliderCache.TryGetElementCache<IItem>(ref cachedElements, ref cachedColliders, other,
                      out IItem newItem))
               {
                  findedItem = newItem;
                  isFinded = true;
               }
            }
            if (isFinded)
            {
               item = findedItem;
               return true;
            }
            else
            {
               item = null;
               return false;
            }
         }

         public void GrabItem(bool grab)
         {
            if (grab&&_player.GrabbedItem != null)
            {
               _player.GrabbedItem.ItemGameObject.transform.parent = null;
               _player.GrabbedItem.SetKinematic(false);
               _player.ThrowItem();
               return;
            }
            if (grab&&TryFindItem(out IItem item)&&item != null&&_player.GrabbedItem == null)
            {
               item.SetKinematic(true);
               item.ItemGameObject.transform.parent = _player.GrabTransform;
               item.ItemGameObject.transform.position = _player.GrabTransform.position;
               _player.GrabItem(item);
            }
         }
      }
      #endregion
      
      #region PlayerMoveController
      public class PlayerMoveController
      {
         private readonly IPlayer _player;
         private readonly IInputManager _inputManager;
         private float _upAxisLook;

         public PlayerMoveController(IPlayer player,IInputManager inputManager)
         {
            _player = player;
            _inputManager = inputManager;
         }
         public void OnMove()
         {
            _player.PlayerCharacterController.Move(_player.PlayerTransform.forward * _inputManager.ForwardDirection *
                                                   _player.Settings.MoveSpeed);
            _player.PlayerCharacterController.Move(_player.PlayerTransform.right * _inputManager.SideDirection *
                                                   _player.Settings.MoveSpeed);
            _player.PlayerTransform.Rotate(0,_inputManager.MouseAxis.x,0);
            _upAxisLook -= _inputManager.MouseAxis.y;
            _player.GrabTransform.localRotation = Quaternion.Euler(Mathf.Clamp(_upAxisLook,-30.0f,30.0f),0,0);
            if (!_player.PlayerCharacterController.isGrounded)
            {
               _player.PlayerCharacterController.Move(-Vector3.up * 9.81f);
            }
         }
      }
      #endregion
      
      #region Input
      public class InputManager
      {
         private readonly IInputManager _inputManager;

         public InputManager(IInputManager inputManager)
         {
            _inputManager = inputManager;
         }

         public void OnPcInputTick()
         {
            _inputManager.SetDirection(Input.GetAxis("Vertical"),Input.GetAxis("Horizontal"));
            _inputManager.SetMouseAxis(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"));
            _inputManager.SetGrab(Input.GetMouseButtonDown(1));
         }
      }
      #endregion
      
      #region Spawner
      public class ItemSpawnManager
      {
         private readonly ItemPoolSpawner _itemPoolSpawner;
         private Transform _spawnTransform;

         public ItemSpawnManager(ItemPoolSpawner itemPoolSpawner,Transform spawnTransform)
         {
            _itemPoolSpawner = itemPoolSpawner;
            _spawnTransform = spawnTransform;
            Spawn();
         }

         public bool CanSpawn()
         {
            bool isFuul = true;
            for (int i = 0; i < _itemPoolSpawner.Items.Count; i++)
            {
               var item = _itemPoolSpawner.Items[i];
               if (!item.ItemGameObject.activeInHierarchy)
               {
                  isFuul = false;
               }
            }
            if (!isFuul)
            {
               return true;
            }
            else
            {
               return false;
            }
         }
         public void Spawn()
         {
            var item = _itemPoolSpawner.TryGetFreeItem();
            if (item != null)
            {
               item.SetKinematic(false);
               item.ItemBody.linearVelocity = Vector3.zero;
               item.ItemBody.angularVelocity = Vector3.zero;
               item.ItemGameObject.transform.position = _spawnTransform.position;
               item.ItemGameObject.transform.rotation = UnityEngine.Quaternion.Euler(Vector3.zero);
            }
         }
      }
      #endregion
      
      #region Cache
      public static class ColliderCache
      {
         public static bool TryGetElementCache<T>(ref List<T> cachedElements, ref List<Collider> cachedColliders,
            Collider other, out T element)
         {
            for (int i = 0; i < cachedColliders.Count; i++)
            {
               var cachedCollider = cachedColliders[i];
               var cachedElement = cachedElements[i];
               if (other == cachedCollider)
               {
                  element = cachedElement;
                  Debug.Log("Cache use");
                  return true;
               }
            }
            if (cachedElements.Count == 0&&other.TryGetComponent<T>(out element))
            {
               cachedElements.Add(element);
               cachedColliders.Add(other);
               Debug.Log("First cache");
               return true;
            }
            if (!cachedColliders.Contains(other) && other.TryGetComponent<T>(out element))
            {
               cachedElements.Add(element);
               cachedColliders.Add(other);
               Debug.Log("New cache");
               return true;
            }
            element = default;
            return false;
         }
      }
      #endregion
   }
}
