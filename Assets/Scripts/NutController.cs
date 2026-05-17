using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class NutController : MonoBehaviour
{
    [Header("Settings Nut")] 
    [SerializeField] private float _returnDuration = 0.35f;
    
    [Header("Screw-in Animation")]
    [SerializeField] private float _screwDuration = 0.8f;
    [SerializeField] private float _screwTurns = 3f;
    [SerializeField] private float _screwStopOffset = 0.1f;

    private Vector3 _originPosition;
    private Quaternion _originRotation;
    private bool _isPlaced;
    private bool _isAnimating;

    private void Awake()
    {
        _originPosition = transform.position;
        _originRotation = transform.rotation;
    }
    
    public bool CanDrag() => !_isPlaced && !_isAnimating;

    public void SnapToSlot(Transform slotTransform)
    {
        _isPlaced = true;
        StartCoroutine(ScrewAnimation(slotTransform));
    }

    public void ReturnToOrigin()
    {
        StartCoroutine(SmoothMove(_originPosition, _originRotation, _returnDuration));
    }

    private IEnumerator ScrewAnimation(Transform slotTransform)
    {
        _isAnimating = true;

        var startPos = transform.position;
        var slotForward = slotTransform.forward;

        var targetPos = slotTransform.position + slotForward * _screwStopOffset;

        var startRot = transform.rotation;
        var slotRot = slotTransform.rotation;

        var elapsed = 0f;

        while (elapsed < _screwDuration)
        {
            elapsed += Time.deltaTime;
            var t = Mathf.SmoothStep(0f, 1f, elapsed / _screwDuration);

            transform.position = Vector3.Lerp(startPos, targetPos, t);

            var zRotation = t * _screwTurns * 360f;
            transform.rotation = slotRot * Quaternion.Euler(0f, 0f, zRotation);

            yield return null;
        }

        transform.position = targetPos;
        transform.rotation = slotRot;

        _isAnimating = false;
    }

    private IEnumerator SmoothMove(Vector3 targetPos, Quaternion targetRot, float duration)
    {
        _isAnimating = true;
        
        var elapsed = 0f;
        var startPos = transform.position;
        var startRot = transform.rotation;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            var time = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.position = Vector3.Lerp(startPos, targetPos, time);
            transform.rotation = Quaternion.Lerp(startRot, targetRot, time);
            yield return null;
        }

        transform.position = targetPos;
        transform.rotation = targetRot;

        _isAnimating = false;
    }
}