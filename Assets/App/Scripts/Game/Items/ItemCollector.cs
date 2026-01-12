using System;
using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private CollisionDetector _collisionDetector;

    public event Action OnPick;

    private void Awake()
    {
        _collisionDetector.LayerMask = _layerMask;    
    }

    private void OnEnable()
    {
        _collisionDetector.OnEnter += PickCoin;
    }

    private void OnDisable()
    {
        _collisionDetector.OnEnter -= PickCoin;
    }

    private void PickCoin(GameObject gameObject)
    {
        if (!gameObject.TryGetComponent<PickableItem>(out var item)) return;

        item.Pick();
        OnPick?.Invoke();
    }
}
