using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuGenerator : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button _playButton;
    [SerializeField] private GameObject _levelsPanel;
    [SerializeField] private Button _backButton;
    [SerializeField] private Transform _gridContainer;
    [SerializeField] private LevelButton _levelButtonPrefab;

    [Header("Config")]
    [SerializeField] private int _totalLevels = 20;
    [SerializeField] private int _firstLockedLevel = 16;
    [SerializeField] private int[] _starsPerLevel;

    private readonly List<LevelButton> _buttons = new List<LevelButton>();

    private void Start()
    {
        _playButton.onClick.AddListener(OpenLevels);
        _backButton.onClick.AddListener(CloseLevels);
        _levelsPanel.SetActive(false);
        Generate();
    }

    public void OpenLevels()
    {
        _playButton.gameObject.SetActive(false);
        _levelsPanel.SetActive(true);
    }

    public void CloseLevels()
    {
        _levelsPanel.SetActive(false);
        _playButton.gameObject.SetActive(true);
    }

    private void Generate()
    {
        foreach (var b in _buttons) if (b != null) Destroy(b.gameObject);
        _buttons.Clear();

        for (int i = 1; i <= _totalLevels; i++)
        {
            var data = new LevelData
            {
                IsLocked = _firstLockedLevel > 0 && i >= _firstLockedLevel,
                Stars = _getStars(i)
            };

            var btn = Instantiate(_levelButtonPrefab, _gridContainer);
            btn.Setup(i, data);
            _buttons.Add(btn);
        }
    }

    private int _getStars(int levelNumber)
    {
        if (_starsPerLevel != null && levelNumber - 1 < _starsPerLevel.Length)
            return Mathf.Clamp(_starsPerLevel[levelNumber - 1], 0, 3);

        return Random.Range(0, 4);
    }
}
