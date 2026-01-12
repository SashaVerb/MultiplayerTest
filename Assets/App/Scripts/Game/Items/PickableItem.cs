using Fusion;
using System;

public class PickableItem : NetworkBehaviour
{
    public event Action OnPick;

    public void Pick()
    {
        OnPick?.Invoke();
        Runner.Despawn(Object);
    }
}
