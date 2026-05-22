using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ResourceStorage))]
[RequireComponent(typeof(ResourceScanner))]
public class BaseCenter : MonoBehaviour
{
    [Header("Prefabs & Setup")]
    [SerializeField] private Unit _unitPrefab;
    [SerializeField] private GameObject _flagObject;
    [SerializeField] private Transform _spawnPoint;

    [Header("Starting Settings")]
    [SerializeField] private List<Unit> _startingUnits = new List<Unit>();

    [Header("Costs & Limits")]
    [SerializeField] private int _unitCost = 3;
    [SerializeField] private int _baseCost = 5;
    [SerializeField] private int _minUnitsToKeep = 1;

    private ResourceTracker _tracker;
    private ResourcePool _pool;
    private BaseSpawner _spawner;
    private ResourceStorage _storage;
    private ResourceScanner _scanner;

    private List<Unit> _allUnits = new List<Unit>();
    private Queue<Unit> _idleQueue = new Queue<Unit>();

    private bool _isFlagPlaced;
    private Vector3 _flagPosition;
    private GameObject _flagInstance;

    private void Awake()
    {
        _storage = GetComponent<ResourceStorage>();
        _scanner = GetComponent<ResourceScanner>();
    }

    private void Update()
    {
        if (_tracker == null || _pool == null) return;

        HandleStrategicTasks();
        HandleGatheringTasks();
    }

    public void Initialize(ResourceTracker tracker, ResourcePool pool, BaseSpawner spawner)
    {
        _tracker = tracker;
        _pool = pool;
        _spawner = spawner;

        _scanner.Initialize(_tracker);

        foreach (Unit unit in _startingUnits)
        {
            RegisterUnit(unit);
        }
        _startingUnits.Clear();
    }

    public void SetTargetFlag(Vector3 position)
    {
        _flagPosition = position;
        _isFlagPlaced = true;

        if (_flagInstance == null && _flagObject != null)
        {
            _flagInstance = Instantiate(_flagObject, position, Quaternion.identity);
        }
        else if (_flagInstance != null)
        {
            _flagInstance.SetActive(true);
            _flagInstance.transform.position = position;
        }
    }

    public void RegisterUnit(Unit unit)
    {
        if (!_allUnits.Contains(unit))
        {
            _allUnits.Add(unit);
            _idleQueue.Enqueue(unit);

            unit.OnResourceDelivered += HandleResourceDelivered;
            unit.OnBaseBuilt += HandleBaseBuilt;
        }
    }

    private void SpawnNewUnit()
    {
        Unit newUnit = Instantiate(_unitPrefab, _spawnPoint.position, Quaternion.identity);
        RegisterUnit(newUnit);
    }

    public void UnregisterUnit(Unit unit)
    {
        if (_allUnits.Contains(unit))
        {
            _allUnits.Remove(unit);

            unit.OnResourceDelivered -= HandleResourceDelivered;
            unit.OnBaseBuilt -= HandleBaseBuilt;
        }
    }

    private void HandleStrategicTasks()
    {
        if (_isFlagPlaced)
        {
            if (_allUnits.Count > _minUnitsToKeep && _storage.Count >= _baseCost && _idleQueue.Count > 0)
            {
                _storage.TrySpend(_baseCost);
                Unit builder = _idleQueue.Dequeue();
                builder.AssignBuildTask(_flagPosition);

                ResetFlag();
            }
        }
        else
        {
            if (_storage.Count >= _unitCost)
            {
                _storage.TrySpend(_unitCost);
                SpawnNewUnit();
            }
        }
    }

    private void HandleGatheringTasks()
    {
        while (_idleQueue.Count > 0)
        {
            if (_tracker.TryAllocateResource(transform.position, out Resource resource))
            {
                Unit unit = _idleQueue.Dequeue();
                unit.AssignGatherTask(resource, transform);
            }
            else
            {
                break;
            }
        }
    }
    private void HandleResourceDelivered(Unit unit, Resource deliveredResource)
    {
        _storage.RegisterDelivery();
        _tracker.RemoveDeliveredResource(deliveredResource);
        _pool.Release(deliveredResource);

        _idleQueue.Enqueue(unit);
    }

    private void HandleBaseBuilt(Unit builder, Vector3 position)
    {
        UnregisterUnit(builder);

        _spawner.Spawn(position, builder);
    }

    private void ResetFlag()
    {
        _isFlagPlaced = false;

        if (_flagInstance != null)
        {
            _flagInstance.SetActive(false);
        }
    }
}