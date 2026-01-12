using Fusion;
using System.Collections;
using UnityEngine;

public class ObjectSpawner : NetworkBehaviour
{
    [SerializeField, Range(0.1f, 10f)] private float _interval;
    [SerializeField] private NetworkPrefabRef _prefab;
    [SerializeField] private Vector3 _limitSize;

    private IPositionProvider _positionProvider;
    private float _timer;

    public bool IsStoped { get; set; }

    public override void Spawned()
    {
        if (Object.HasStateAuthority)
        {
            _positionProvider = new RandomPositionProvider(new Bounds(transform.position, _limitSize));
            StartCoroutine(SpawnWithInterval());
        }
    }

    private IEnumerator SpawnWithInterval()
    {
        _timer = 0f;
        while (true) {
            while (_timer < _interval)
            {
                _timer += Time.deltaTime;
                yield return new WaitWhile(() => IsStoped);
            }

            _timer = 0f;
            Runner.Spawn(_prefab, _positionProvider.GetPosition(), Quaternion.identity);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, _limitSize);
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}
