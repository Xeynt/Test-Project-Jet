using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    private float speed = 0;
    private float boundaryX = 0;
    [SerializeField]
    private Rigidbody rigidbody;
    /// <summary>
    /// Delegate to be called when the player hits a ring.
    /// </summary>
    public delegate void OnHitRingDelegate();
    public OnHitRingDelegate onHitRingDelegate; 

    private void OnValidate()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    public void Init(OnHitRingDelegate onHitRingDelegate, float speed, float boundaryX)
    {
        this.onHitRingDelegate = onHitRingDelegate;
        this.speed = speed;
        this.boundaryX = boundaryX;
    }

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
            if (rigidbody.position.x > -boundaryX)
                rigidbody.linearVelocity = rigidbody.linearVelocity + (Vector3.right * -1 * speed * 0.1F);
            else
                rigidbody.linearVelocity = new Vector3(Mathf.Clamp(rigidbody.linearVelocity.x, 0, speed), rigidbody.linearVelocity.y, rigidbody.linearVelocity.z);

        if (Input.GetKey(KeyCode.RightArrow))
            if (rigidbody.position.x < boundaryX)
                rigidbody.linearVelocity = rigidbody.linearVelocity + (Vector3.right * speed * 0.1F);
            else
                rigidbody.linearVelocity = new Vector3(Mathf.Clamp(rigidbody.linearVelocity.x, -speed, 0), rigidbody.linearVelocity.y, rigidbody.linearVelocity.z);

        if (!Input.GetKey(KeyCode.LeftArrow) && !Input.GetKey(KeyCode.RightArrow))
            rigidbody.linearVelocity = new Vector3(0, rigidbody.linearVelocity.y, rigidbody.linearVelocity.z);

        rigidbody.linearVelocity = new Vector3(rigidbody.linearVelocity.x, rigidbody.linearVelocity.y, speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (null != other.GetComponent<Ring>())
        {
            onHitRingDelegate?.Invoke();
            other.gameObject.SetActive(false);
        }
    }
}
