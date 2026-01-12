using Fusion;
using System;
using UnityEngine;

public class CollisionDetector : NetworkBehaviour
{
    public LayerMask LayerMask { get; set; }

    public event Action<GameObject> OnEnter;

    private void OnCollisionEnter(Collision collision)
    {
        if (!Runner.IsServer) return;

        if(((collision.gameObject.layer << 1) & LayerMask) != 0)
            OnEnter?.Invoke(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!Runner.IsServer) return;

        if (((1 << other.gameObject.layer) & LayerMask) != 0)
            OnEnter?.Invoke(other.gameObject);
    }
}
