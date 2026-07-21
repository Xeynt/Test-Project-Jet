using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractUIMenu : MonoBehaviour
{
    [SerializeField]
    private bool activeOnStart = false;
    private static List<AbstractUIMenu> activeUIMenu = new List<AbstractUIMenu>();
    [Tooltip("Optional subwindow that will animate in when this menu is activated.")]
    [SerializeField]
    private Transform subWindow = null;
    [Tooltip("The offset from the subwindow's default position that it will start at when animating in.")]
    [SerializeField] 
    private float subWindowXOffset = -150f;
    private Vector3 subWindowDefaultPosition = Vector3.zero;

    public virtual void Awake()
    {
        activeUIMenu.Add(this);
        if (subWindow != null)
            subWindowDefaultPosition = subWindow.localPosition;
    }

    private void OnEnable()
    {
        if (null != subWindow)
        {
            StartCoroutine(AnimateSubWindowIn());
        }
    }

    /// <summary>
    /// Animates the subwindow into view by moving it from an offset position to its default position.
    /// </summary>
    /// <returns></returns>
    private IEnumerator AnimateSubWindowIn()
    {
        subWindow.localPosition = subWindow.localPosition + new Vector3(subWindowXOffset, 0, 0);
        while (subWindow.localPosition != subWindowDefaultPosition)
        {
            yield return null;
            subWindow.localPosition = Vector3.Slerp(subWindow.localPosition, subWindowDefaultPosition, 5 * Time.deltaTime);
        }
    }

    private void Start()
    {
        gameObject.SetActive(activeOnStart);
    }

    /// <summary>
    /// Activates this UI menu and deactivates all other UI menus in the activeUIMenu list.
    /// </summary>
    public void SetActiveAndDeactivateAllOtherUIMenus()
    {
        gameObject.SetActive(true);
        foreach (var menu in activeUIMenu)
        {
            if (menu != this)
            {
                menu.gameObject.SetActive(false);
            }
        }
    }

    public void SetActive(bool value)
    {
        gameObject.SetActive(value);
    }
}