using UnityEngine;

public class BaseSelector : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private LayerMask _baseLayer;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _raycastDistance = 100f; 

    private BaseCenter _selectedBase;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleLeftClick();
        }
    }

    private void HandleLeftClick()
    {
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit baseHit, _raycastDistance, _baseLayer))
        {
            if (baseHit.collider.TryGetComponent(out BaseCenter clickedBase))
            {
                _selectedBase = clickedBase;
                return;
            }
        }

        if (_selectedBase != null)
        {
            if (Physics.Raycast(ray, out RaycastHit groundHit, _raycastDistance, _groundLayer))
            {
                _selectedBase.SetTargetFlag(groundHit.point);
                _selectedBase = null;
            }
        }
    }
}