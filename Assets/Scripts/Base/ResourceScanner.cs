using UnityEngine;

public class ResourceScanner : MonoBehaviour
{
    [SerializeField] private float _radius = 15f;
    [SerializeField] private LayerMask _layer;

    private ResourceTracker _tracker;
    private Collider[] _scanResults = new Collider[30];

    private void Awake()
    {
        _tracker = GetComponent<ResourceTracker>();
    }

    private void Update()
    {
        Scan();
    }

    private void Scan()
    {
        int hitsCount = Physics.OverlapSphereNonAlloc(transform.position, _radius, _scanResults, _layer);

        for (int i = 0; i < hitsCount; i++)
        {
            if (_scanResults[i].TryGetComponent(out Resource resource))
            {
                if (resource.IsClaimed == false)
                {
                    _tracker.RegisterFoundResource(resource);
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Gizmos.DrawSphere(transform.position, _radius);
    }
}