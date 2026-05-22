using UnityEngine;

public class InitialBaseSetup : MonoBehaviour
{
    [SerializeField] private BaseCenter _startingBase;
    [SerializeField] private ResourceTracker _tracker;
    [SerializeField] private ResourcePool _pool;
    [SerializeField] private BaseSpawner _spawner;

    private void Start()
    {
        _startingBase.Initialize(_tracker, _pool, _spawner);
    }
}