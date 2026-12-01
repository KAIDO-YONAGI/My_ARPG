using System;
using UnityEngine;

namespace Pipeline.SO.Events
{
    /// <summary>
    /// 玩家出生位置广播：场景组加载完成后由 <see cref="Pipeline.Scene.SceneChanger"/> 发布，
    /// 玩家侧经 PlayerLocator 订阅并应用，场景切换不直接持有玩家对象。
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerSpawnEventSO", menuName = "Events/PlayerSpawnEventSO", order = 2)]
    public class PlayerSpawnEventSO : ScriptableObject
    {
        public event Action<Vector3> PlayerSpawnEvent;

        public void RaisePlayerSpawnEvent(Vector3 position)
        {
            PlayerSpawnEvent?.Invoke(position);
        }
    }
}
