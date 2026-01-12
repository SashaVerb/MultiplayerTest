using UnityEngine;

public class RandomPositionProvider : IPositionProvider
{
    public Bounds Limit { get; set; }

    public RandomPositionProvider(Bounds positionBounds)
    {
        Limit = positionBounds;
    }

    public Vector3 GetPosition()
    {
        return Limit.min + Vector3.Scale(Limit.size, new Vector3(Random.value, Random.value, Random.value));
    }
}
