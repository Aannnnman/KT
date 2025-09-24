using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] private Button _timerButton;
    [SerializeField] private Image _timerImage;
    [SerializeField] private Text _timerCounterText;
    [SerializeField] private float _maxTime;

    private float _currentTime;
    private bool _isTimerActive;
    private int _timerCounter = 0;

    private void Awake()
    {
        _timerButton.onClick.AddListener(StartTimer);
    }

    private void Update()
    {
        UpdateTimer();
    }

    private void OnDestroy()
    {
        _timerButton.onClick.RemoveListener(StartTimer);
    }

    private void StartTimer()
    {
        if (!_isTimerActive)
        {
            _isTimerActive = true;
            _currentTime = _maxTime;
            _timerButton.interactable = false;
            ++_timerCounter;
            UpdateTimerCounterText();
        }
    }

    private void UpdateTimer()
    {
        if (_isTimerActive)
        {
            if (_currentTime > 0f)
            {
                _currentTime -= Time.deltaTime;
                _timerImage.fillAmount = _currentTime / _maxTime;
            }
            else
            {
                _isTimerActive = false;
                _timerButton.interactable = true;
                _timerImage.fillAmount = 1f;
            }
        }
    }

    private void UpdateTimerCounterText()
    {
        _timerCounterText.text = _timerCounter.ToString();
    }
}
