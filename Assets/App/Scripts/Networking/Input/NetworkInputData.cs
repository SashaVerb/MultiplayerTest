using Fusion;
using UnityEngine;

public struct NetworkInputData : INetworkInput
{
    public Vector2 Direction;

    public NetworkInputData(Vector2 direction)
    {
        this.Direction = direction;
    }
}
