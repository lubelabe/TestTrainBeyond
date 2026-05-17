using System;
using UnityEngine;

public class OrderController : MonoBehaviour
{
    public event Action OnCorrectPlacement;
    public event Action OnWrongPlacement;
    public event Action OnComplete;
    
    [Header("Correct order of bolts")]
    [SerializeField] private BoltController[] _correctSequence;

    private int _currentStep;
    private bool _isComplete;

    public bool TryPlace(BoltController bolt)
    {
        if (_isComplete)
        {
            return false;
        }

        if (_correctSequence[_currentStep] == bolt)
        {
            _currentStep++;

            if (_currentStep >= _correctSequence.Length)
            {
                _isComplete = true;
                OnComplete?.Invoke();
            }
            else
            {
                OnCorrectPlacement?.Invoke();
            }
            return true;
        }
        
        OnWrongPlacement?.Invoke();
        return false;
    }
}