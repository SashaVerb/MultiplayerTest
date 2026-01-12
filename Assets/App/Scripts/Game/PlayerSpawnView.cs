using Fusion;
using System.Collections;
using UnityEngine;

public class PlayerSpawnView : NetworkBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Material _controlledPlayer;
    [SerializeField] private Material _otherPlayer;

    [SerializeField] private GameObject _marker;
    [SerializeField] private float _markerDuration;

    private Coroutine _coroutine;

    public override void Spawned()
    {
        if(Object.HasInputAuthority)
        {
            _renderer.material = _controlledPlayer;
            ShowMarker();
        }
        else
        {
            _renderer.material = _otherPlayer;
            _marker.SetActive(false);
        }
    }

    private void ShowMarker()
    {
        if (_coroutine != null) return;

        _coroutine = StartCoroutine(ShowMarkerForSeconds(_markerDuration));
    }

    private IEnumerator ShowMarkerForSeconds(float seconds)
    {
        _marker.SetActive(true);

        yield return new WaitForSeconds(seconds);

        _marker.SetActive(false);

        _coroutine = null;
    }
}
