using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
    private Rigidbody _rb;
    private Ball _ball;
    private float throwPower = 10f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public void Throw()
    {
        _rb.AddForce(new Vector3(0, 0, throwPower));
    }
}
