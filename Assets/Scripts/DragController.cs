using UnityEngine;

public class DragController : MonoBehaviour
{
    [Header("Settings for drag nut")]
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _nutLayer;
    [SerializeField] private float _dragHeight = 1f;

    private NutController _dragging = null;
    private Plane _dragPlane;
    private BoltController[] _allSlots;

    private void Start()
    {
        _allSlots = FindObjectsByType<BoltController>(FindObjectsSortMode.None);

        if (_camera == null)
            _camera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) TryPickUp();
        if (Input.GetMouseButton(0) && _dragging != null) DragUpdate();
        if (Input.GetMouseButtonUp(0) && _dragging != null) TryDrop();
    }

    private void TryPickUp()
    {
        var ray = _camera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _nutLayer)) return;

        var nut = hit.collider.GetComponent<NutController>();

        if (nut == null || !nut.CanDrag()) return;

        _dragging = nut;
        _dragPlane = new Plane(_camera.transform.forward, _dragging.transform.position);
    }

    private void DragUpdate()
    {
        var ray = _camera.ScreenPointToRay(Input.mousePosition);

        if (_dragPlane.Raycast(ray, out var distance))
            _dragging.transform.position = ray.GetPoint(distance);
    }

    private void TryDrop()
    {
        var nearestSlot = FindNearestSlot();

        if (nearestSlot != null)
        {
            nearestSlot.TryReceiveNut(_dragging);
        }
        else
        {
            _dragging.ReturnToOrigin();
        }

        _dragging = null;
    }

    private BoltController FindNearestSlot()
    {
        BoltController nearest = null;
        var nearestDistance = Mathf.Infinity;

        foreach (var slot in _allSlots)
        {
            if (slot.IsOccupied) continue;

            var distance = Vector3.Distance(_dragging.transform.position, slot.transform.position);

            if (distance < slot.SnapRadius && distance < nearestDistance)
            {
                nearest = slot;
                nearestDistance = distance;
            }
        }

        return nearest;
    }
}