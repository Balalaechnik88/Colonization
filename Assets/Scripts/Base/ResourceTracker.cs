using System.Collections.Generic;
using UnityEngine;

public class ResourceTracker : MonoBehaviour
{
    private List<Resource> _availableResources = new List<Resource>();
    private List<Resource> _allocatedResources = new List<Resource>();

    public void RegisterFoundResource(Resource resource)
    {
        if (_availableResources.Contains(resource) == false && _allocatedResources.Contains(resource) == false)
        {
            _availableResources.Add(resource);
        }
    }

    public bool TryAllocateResource(Vector3 basePosition, out Resource resource)
    {
        resource = null;

        for (int i = _availableResources.Count - 1; i >= 0; i--)
        {
            if (_availableResources[i].IsClaimed)
            {
                _availableResources.RemoveAt(i);
            }
        }

        if (_availableResources.Count == 0)
        {
            return false;
        }

        float closestDistance = float.MaxValue;
        int closestIndex = -1;

        for (int i = 0; i < _availableResources.Count; i++)
        {
            float distance = Vector3.Distance(basePosition, _availableResources[i].transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        if (closestIndex != -1)
        {
            resource = _availableResources[closestIndex];
            _availableResources.RemoveAt(closestIndex);
            _allocatedResources.Add(resource);
            return true;
        }

        return false;
    }

    public void RemoveDeliveredResource(Resource resource)
    {
        _allocatedResources.Remove(resource);
    }
}