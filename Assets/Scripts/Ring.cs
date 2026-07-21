using System.Collections.Generic;
using UnityEngine;

public class Ring : MonoBehaviour
{
    public LinkedListNode<Ring> node = null;
    public delegate void OnDisableDelegate(LinkedListNode<Ring> node);
    public OnDisableDelegate onDisableDelegate;

    private void OnBecameInvisible()
    {
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        onDisableDelegate?.Invoke(node);
    }
}
