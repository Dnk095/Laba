using System.Collections.Generic;
using UnityEngine;

public class BallsPool : MonoBehaviour
{
    [SerializeField] private Ball _prefab;

    private List<Ball> _balls;

    private int _minValue = 10;

    private void Awake()
    {
        _balls = new List<Ball>();

        Create();
    }

    private void Create()
    {
        for (int i = 0; i < _minValue; i++)
        {
            _balls.Add(Instantiate(_prefab));
            _balls[i].gameObject.SetActive(false);
            _balls[i].transform.parent = transform;
        }
    }

    public Ball GetBalls()
    {
        for (int i = 0; i < _minValue; i++)
        {
            if (!_balls[i].gameObject.activeInHierarchy)
            {
                _balls[i].gameObject.SetActive(true);

                return _balls[i];
            }
        }

        return null;
    }

}

