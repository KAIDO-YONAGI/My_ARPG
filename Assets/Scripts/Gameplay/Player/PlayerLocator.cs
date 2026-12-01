using Contracts.Base;
using Pipeline.SO.Events;
using UnityEngine;

namespace Gameplay.Player
{
    /// <summary>
    /// 玩家位置定位器：给存档系统（SaveDataManager）提供玩家当前坐标；
    /// 订阅场景组加载完成后的出生位置广播，把玩家根节点同步到 SceneChanger 下发的坐标。
    /// </summary>
    public class PlayerLocator : YSingleton<PlayerLocator>
    {
        [SerializeField] private Transform playerTransform;
        [SerializeField] private PlayerSpawnEventSO playerSpawnEvent;

        private void OnEnable()
        {
            playerSpawnEvent.PlayerSpawnEvent += OnPlayerSpawn;
        }

        private void OnDisable()
        {
            playerSpawnEvent.PlayerSpawnEvent -= OnPlayerSpawn;
        }

        private void OnPlayerSpawn(Vector3 position)
        {
            playerTransform.position = position;
        }

        public Vector3 GetPosition() => playerTransform.position;
    }
}
