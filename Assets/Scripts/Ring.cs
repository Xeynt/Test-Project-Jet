using UnityEngine;

public class Ring : MonoBehaviour
{
    public delegate void OnDisableDelegate(Ring ring);
    public OnDisableDelegate onDisableDelegate;

    private void OnBecameInvisible()
    {
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        onDisableDelegate?.Invoke(this);
    }
}
