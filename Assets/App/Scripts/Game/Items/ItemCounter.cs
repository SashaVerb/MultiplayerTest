using Fusion;
using System;
using TMPro;
using UnityEngine;

public class ItemCounter : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI _label;
    [SerializeField] private ItemCollector _itemCollector;

    [Networked]
    [OnChangedRender(nameof(HandleCountChanged))]
    [HideInInspector]
    public int Count { get; private set; }

    public event Action<int> OnCountChange;

    private void Start()
    {
        UpdateView();
    }

    private void OnEnable()
    {
        _itemCollector.OnPick += Increment;                    
    }

    private void OnDisable()
    {
        _itemCollector.OnPick -= Increment;
    }

    public void Increment()
    {
        Count++;
    }

    private void HandleCountChanged()
    {
        OnCountChange?.Invoke(Count);
        UpdateView();
    }

    private void UpdateView()
    {
        _label.text = Count.ToString();
    }
}
