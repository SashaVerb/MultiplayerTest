using UnityEngine;

public interface IPositionProvider
{
    Bounds Limit { get; set; }

    Vector3 GetPosition();
}