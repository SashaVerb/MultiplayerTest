using Fusion;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MessageSender : NetworkBehaviour
{
    [SerializeField] private InputActionReference _actionReference;
    [SerializeField] private TextMeshProUGUI _label;

    private Coroutine _coroutine;

    private void Start()
    {
        _label.enabled = false;
    }

    private void OnEnable()
    {
        _actionReference.action.performed += ShowMessage;
    }
    private void OnDisable()
    {
        _actionReference.action.performed -= ShowMessage;
    }

    private void ShowMessage(InputAction.CallbackContext context)
    {
        if (Object.HasInputAuthority)
        {
            RPC_ShowMessage();
        }
    }

    private IEnumerator ShowMessageForSeconds(float seconds)
    {
        _label.enabled = true;
        yield return new WaitForSeconds(seconds);
        _label.enabled = false;
        _coroutine = null;
    }

    [Rpc(RpcSources.InputAuthority, RpcTargets.All)]
    private void RPC_ShowMessage()
    {
        if (_coroutine != null) return;

        _coroutine = StartCoroutine(ShowMessageForSeconds(3f));
    }
}
