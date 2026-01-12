using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;

public class NetworkInputSender : MonoBehaviour
{
    [SerializeField] private InputActionReference _actionReference;
    [SerializeField] private NetworkCallbackReceiver _networkCallbackReceiver;

    private void OnEnable()
    {
        _networkCallbackReceiver.OnNeedInput += SetInput;
    }

    private void OnDisable()
    {
        _networkCallbackReceiver.OnNeedInput -= SetInput;
    }

    public Vector2 GetDirection() => _actionReference.action.ReadValue<Vector2>();

    private void SetInput(NetworkRunner runner, NetworkInput input)
    {
        NetworkInputData inputData = new NetworkInputData(GetDirection());

        input.Set(inputData);
    }
}
