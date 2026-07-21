using UnityEngine;
using UnityEngine.UI;

public class UIMenuStartGame : AbstractUIMenu
{
    [SerializeField]
    private Button startButton;
    [SerializeField]
    private AbstractUIMenu uIMenuHowToPlay;

    private void OnValidate()
    {
        startButton = GetComponentInChildren<Button>();
    }

    public override void Awake()
    {
        base.Awake();
        startButton.onClick.AddListener(StartGame);
    }

    private void StartGame()
    {
        uIMenuHowToPlay.SetActive(true);
    }
}
