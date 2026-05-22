using System.Collections.Generic;
using UnityEngine;

public class BaseCenter : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private ResourcePool _pool; 

    [Header("Prefabs & Setup")]
    [SerializeField] private BaseCenter _basePrefab;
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
    private ResourceStorage _storage;

    private List<Unit> _allUnits = new List<Unit>();
    private Queue<Unit> _idleQueue = new Queue<Unit>();

    private bool _isFlagPlaced;
    private Vector3 _flagPosition;
    private GameObject _flagInstance;

    private void Awake()
    {
        _tracker = GetComponent<ResourceTracker>();
        _storage = GetComponent<ResourceStorage>();
    }

    private void Start()
    {
        foreach (Unit unit in _startingUnits)
        {
            RegisterUnit(unit);
        }
    }

    private void Update()
    {
        HandleStrategicTasks();
        HandleGatheringTasks();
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
                resource.IsClaimed = true;

                Unit unit = _idleQueue.Dequeue();
                unit.AssignGatherTask(resource, transform);
            }
            else
            {
                break;
            }
        }
    }

    private void SpawnNewUnit()
    {
        Unit newUnit = Instantiate(_unitPrefab, _spawnPoint.position, Quaternion.identity);
        RegisterUnit(newUnit);
    }

    public void RegisterUnit(Unit unit)
    {
        if (_allUnits.Contains(unit) == false)
        {
            _allUnits.Add(unit);
            _idleQueue.Enqueue(unit);

            unit.OnResourceDelivered += HandleResourceDelivered;
            unit.OnBaseBuilt += HandleBaseBuilt;
        }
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

    private void HandleResourceDelivered(Unit unit, Resource deliveredResource)
    {
        _storage.RegisterDelivery();
        _tracker.RemoveDeliveredResource(deliveredResource);

        deliveredResource.IsClaimed = false;
        _pool.Release(deliveredResource);

        _idleQueue.Enqueue(unit);
    }

    private void HandleBaseBuilt(Unit builder, Vector3 position)
    {
        BaseCenter newBase = Instantiate(_basePrefab, position, Quaternion.identity);

        newBase.InitDependencies(_pool);

        UnregisterUnit(builder);
        newBase.RegisterUnit(builder);

        builder.SetIdle();
    }

    public void InitDependencies(ResourcePool pool)
    {
        _pool = pool;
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