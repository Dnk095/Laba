using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hand : MonoBehaviour
{
    [SerializeField] private BallsPool _balls;
    [SerializeField] private InputReader _inputReader;

    private Ball _ball;

    private void OnEnable()
    {
        _inputReader.Shoting += OnShoting;
    }

    private void OnDisable()
    {
        _inputReader.Shoting -= OnShoting;
    }

    private void OnShoting()
    {
        _ball=_balls.GetBalls();
        _ball.transform.position=transform.position;
    }
}
