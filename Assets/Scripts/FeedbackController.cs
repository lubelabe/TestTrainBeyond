using System.Collections;
using TMPro;
using UnityEngine;

public class FeedbackController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private OrderController _puzzleController;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private GameObject _alertWrongPanel;
    [SerializeField] private GameObject _successPanel;

    [Header("Configuración")]
    [SerializeField] private float _messageDuration = 2f;
    [SerializeField] private Color _correctColor = Color.green;
    [SerializeField] private Color _wrongColor = Color.red;

    private Coroutine _messageCoroutine;

    private void OnEnable()
    {
        _puzzleController.OnCorrectPlacement += HandleCorrect;
        _puzzleController.OnWrongPlacement += HandleWrong;
        _puzzleController.OnComplete += HandleComplete;
    }

    private void OnDisable()
    {
        _puzzleController.OnCorrectPlacement -= HandleCorrect;
        _puzzleController.OnWrongPlacement -= HandleWrong;
        _puzzleController.OnComplete -= HandleComplete;
    }

    private void Start()
    {
        _alertWrongPanel.gameObject.SetActive(false);
        _successPanel.SetActive(false);
    }

    private void HandleCorrect()
    {
        ShowMessage("¡Is correct!", _correctColor);
    }

    private void HandleWrong()
    {
        ShowMessage("¡Try again, that's not the correct order!", _wrongColor);
    }

    private void HandleComplete()
    {
        _alertWrongPanel.gameObject.SetActive(false);
        _successPanel.SetActive(true);
    }

    private void ShowMessage(string message, Color color)
    {
        if (_messageCoroutine != null)
            StopCoroutine(_messageCoroutine);

        _messageCoroutine = StartCoroutine(DisplayMessage(message, color));
    }

    private IEnumerator DisplayMessage(string message, Color color)
    {
        _messageText.text = message;
        _messageText.color = color;
        _alertWrongPanel.gameObject.SetActive(true);

        yield return new WaitForSeconds(_messageDuration);

        _alertWrongPanel.gameObject.SetActive(false);
        _messageCoroutine = null;
    }
}
