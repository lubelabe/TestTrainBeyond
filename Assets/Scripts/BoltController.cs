using UnityEngine;

public class BoltController : MonoBehaviour
{
    public bool IsOccupied => _isOccupied;
    public float SnapRadius => _snapRadius;
    
    [Header("References to scripts")]
    [SerializeField] private OrderController _orderController;

    [Header("Settings bolt")]
    [SerializeField] private float _snapRadius = 0.5f;

    private bool _isOccupied = false;

    public bool TryReceiveNut(NutController nut)
    {
        if (_isOccupied) return false;

        var isCorrect = _orderController.TryPlace(this);

        if (isCorrect)
        {
            _isOccupied = true;
            nut.SnapToSlot(transform);
        }
        else
        {
            nut.ReturnToOrigin();
        }

        return isCorrect;
    }
}