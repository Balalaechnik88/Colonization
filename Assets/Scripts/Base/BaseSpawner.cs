using UnityEngine;

public class BaseSpawner : MonoBehaviour
{
    [SerializeField] private BaseCenter _basePrefab;
    [SerializeField] private ResourceTracker _tracker;
    [SerializeField] private ResourcePool _pool;

    public void Spawn(Vector3 position, Unit builder)
    {
        BaseCenter newBase = Instantiate(_basePrefab, position, Quaternion.identity);

        newBase.Initialize(_tracker, _pool, this);

        newBase.RegisterUnit(builder);
        builder.SetIdle();
    }
}