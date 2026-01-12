using Fusion;
using UnityEngine;

public class PlayerInputController : NetworkBehaviour
{
    [SerializeField] private Movement _movement;

    public override void FixedUpdateNetwork()
    {
        if (!GetInput(out NetworkInputData inputData)) return;

        _movement.Move(Runner.DeltaTime, inputData.Direction);
    }
}
