using UnityEngine;
using System;

public class Unit : MonoBehaviour
{
    [SerializeField] private UnitMover _mover;
    [SerializeField] private ResourceCarrier _carrier;
    [SerializeField] private float _interactDistance = 1.5f;

    private Resource _targetResource;
    private Transform _baseTransform;
    private Vector3 _buildPosition;
    private bool _isBuildingMode;
    private bool _isCarrying;

    public event Action<Unit, Resource> OnResourceDelivered;
    public event Action<Unit, Vector3> OnBaseBuilt;

    public bool IsIdle { get; private set; } = true;


    public void AssignGatherTask(Resource resource, Transform baseTransform)
    {
        _targetResource = resource;
        _baseTransform = baseTransform;

        IsIdle = false;
        _isBuildingMode = false;
        _isCarrying = false;
        _mover.MoveTo(_targetResource.transform.position);
    }

    public void AssignBuildTask(Vector3 flagPosition)
    {
        _buildPosition = flagPosition;

        IsIdle = false;
        _isBuildingMode = true;
        _mover.MoveTo(_buildPosition);
    }

    private void Update()
    {
        if (IsIdle)
        {
            return;
        }

        if (_isBuildingMode)
        {
            HandleMovingToBuildSite();
        }
        else
        {
            if (_isCarrying == false)
            {
                HandleMovingToResource();
            }
            else
            {
                HandleReturningToBase();
            }
        }
    }

    private void HandleMovingToBuildSite()
    {
        if (_mover.HasReachedDestination(_interactDistance))
        {
            SetIdle();
            OnBaseBuilt?.Invoke(this, _buildPosition);
        }
    }

    private void HandleMovingToResource()
    {
        if (_mover.HasReachedDestination(_interactDistance))
        {
            _carrier.Grab(_targetResource);
            _isCarrying = true;
            _mover.MoveTo(_baseTransform.position);
        }
    }

    private void HandleReturningToBase()
    {
        if (_mover.HasReachedDestination(_interactDistance))
        {
            Resource deliveredResource = _carrier.Drop();
            SetIdle();
            OnResourceDelivered?.Invoke(this, deliveredResource);
        }
    }

    public void SetIdle()
    {
        _targetResource = null;
        _isCarrying = false;
        _isBuildingMode = false;
        IsIdle = true;
    }
}