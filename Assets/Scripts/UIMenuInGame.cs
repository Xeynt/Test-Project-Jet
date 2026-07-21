using System.Collections;
using TMPro;
using UnityEngine;

public class UIMenuInGame : AbstractUIMenu
{
    [SerializeField]
    private TextMeshProUGUI timerText, pointsText;
    [SerializeField]
    private AbstractUIMenu uIMenuStartGame;
    [SerializeField]
    private GameManager gameManager;
    /// Used to prevent the game from starting when the menu is first enabled/initialized.
    private bool onceFlag = false;

    public override void Awake()
    {
        base.Awake();
    }

    public void OnEnable()
    {
        if (onceFlag)
            gameManager.StartGame(uIMenuStartGame, timerText, pointsText);
        else
            onceFlag = true;
    }
}
