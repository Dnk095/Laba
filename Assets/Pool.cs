using System.Collections.Generic;
using UnityEngine;

public class Pool : MonoBehaviour
{
    [SerializeField] private Platform _prefab;

    private List<Platform> _platforms;

    private int _minQuantity = 5;

    private void Awake()
    {
        _platforms = new List<Platform>();
    }

    private void Start()
    {
        for (int i = 0; i < _minQuantity; i++)
            Create();
    }

    public Platform Get()
    {
        Platform platform = null;

        if (_platforms.Count == 0)
        {
            Create();
        }

        platform = _platforms[0];

        Spawn(platform);

        return platform;
    }

    private void Spawn(Platform platform)
    {
        platform.gameObject.SetActive(true);
        _platforms.Remove(platform);
        platform.Releasing += Release;
    }

    private void Create()
    {
        Platform platform = Instantiate(_prefab);

        platform.gameObject.SetActive(false);
        _platforms.Add(platform);
    }

    private void Release(Platform platform)
    {
        platform.gameObject.SetActive(false);
        _platforms.Add(platform);
        platform.Releasing -= Release;
    }
}