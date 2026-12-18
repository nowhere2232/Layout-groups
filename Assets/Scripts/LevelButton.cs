using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    [Header("Button")]
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _numberText;

    [Header("Stars")]
    [SerializeField] private Image[] _brightStars;
    [SerializeField] private GameObject[] _darkStars;

    [Header("Lock")]
    [SerializeField] private GameObject _lockIcon;

    public void Setup(int levelNumber, LevelData data)
    {
        _numberText.text = levelNumber.ToString();

        if (data.IsLocked)
        {
            _button.interactable = false;
            _lockIcon.SetActive(true);
            foreach (var s in _brightStars) s.gameObject.SetActive(false);
            foreach (var s in _darkStars) s.SetActive(true);
            return;
        }

        _button.interactable = true;
        _lockIcon.SetActive(false);

        int stars = Mathf.Clamp(data.Stars, 0, 3);
        for (int i = 0; i < 3; i++)
        {
            bool bright = i < stars;
            _brightStars[i].gameObject.SetActive(bright);
            _darkStars[i].SetActive(!bright);
        }
    }

    public Button Button => _button;
}
