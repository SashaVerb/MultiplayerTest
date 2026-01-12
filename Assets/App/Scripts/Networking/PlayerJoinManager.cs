using UnityEngine;
using Fusion;
using System.Collections.Generic;

public class PlayerJoinManager : SimulationBehaviour, IPlayerJoined, IPlayerLeft
{
    [SerializeField] private NetworkPrefabRef _playerPrefab;

    private readonly Dictionary<PlayerRef, NetworkObject> _playerObjects = new();

    public void PlayerJoined(PlayerRef player)
    {
        if (!Runner.IsServer)
            return;

        NetworkObject spawnedObject = Runner.Spawn(_playerPrefab, Vector3.zero, Quaternion.identity, player);
        _playerObjects.Add(player, spawnedObject);
    }

    public void PlayerLeft(PlayerRef player)
    {
        if (!Runner.IsServer)
            return;

        if(_playerObjects.Remove(player, out NetworkObject playerObject))
        {
            Runner.Despawn(playerObject);
        }
    }
}
