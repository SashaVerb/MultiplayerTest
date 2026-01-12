using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private float _speed;

    public void Move(float deltaTime, Vector2 direction)
    {
        transform.position += new Vector3(direction.x, 0f, direction.y) * deltaTime * _speed;
    }
}
