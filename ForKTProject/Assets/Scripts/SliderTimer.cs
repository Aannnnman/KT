using UnityEngine;
using UnityEngine.UI;

public class SliderTimer : MonoBehaviour
{
    [SerializeField] private Button _timerButton;
    [SerializeField] private Slider _sliderTimer;
    [SerializeField] private Text _recourceText;
    [SerializeField] private float _maxTime;

    private float _currentTime;
    private int _recource;

    private void Awake()
    {
        _timerButton.onClick.AddListener(MinusRecource);
    }

    private void Update()
    {
        UpdateSliderTimer();
        TimerButtonCheck();
    }

    private void OnDestroy()
    {
        _timerButton.onClick.RemoveListener(MinusRecource);
    }

    private void UpdateSliderTimer()
    {
        if (_currentTime < _maxTime)
        {
            _currentTime += Time.deltaTime;
            _sliderTimer.value = _currentTime / _maxTime;
        }
        else
        {
            _recource += 3;
            UpdateRecourceText();
            _currentTime = 0f;
        }
    }

    private void UpdateRecourceText()
    {
        _recourceText.text = _recource.ToString();
    }

    private void TimerButtonCheck()
    {
        _timerButton.interactable = _recource < 5 ? false : true;
    }

    private void MinusRecource()
    {
        _recource -= 5;
        UpdateRecourceText();
    }
}
