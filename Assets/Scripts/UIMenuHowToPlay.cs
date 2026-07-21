using UnityEngine;
using UnityEngine.UI;

public class UIMenuHowToPlay : AbstractUIMenu
{
    [SerializeField]
    private Button continueButton;
    [SerializeField]
    private AbstractUIMenu uIMenuInGame;

    private void OnValidate()
    {
        continueButton = GetComponentInChildren<Button>();
    }

    public override void Awake()
    {
        base.Awake();
        continueButton.onClick.AddListener(ContinueGame);
    }

    private void ContinueGame()
    {
        uIMenuInGame.SetActiveAndDeactivateAllOtherUIMenus();
    }
}
