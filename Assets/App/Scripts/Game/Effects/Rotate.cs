using UnityEngine;

public class Rotate : MonoBehaviour
{
    [SerializeField] private Vector3 _axisSpeed;

    private void Update()
    {
        transform.rotation *= Quaternion.Euler(_axisSpeed * Time.deltaTime);
    }
}
