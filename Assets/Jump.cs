using UnityEngine;

public class Jump : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private int _jumpScore = 320;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _inputReader.Jumping += Jumper;
    }

    private void OnDisable()
    {
        _inputReader.Jumping -= Jumper;
    }


    private void Jumper()
    {
        _rb.AddForce(0, _jumpScore, 0);
    }
}
