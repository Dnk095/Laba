using System;
using System.Collections.Generic;
using UnityEngine;

public class MonumentPool : MonoBehaviour
{
    [SerializeField] private Monument _prefub;

    [NonSerialized] public List<Monument> _objects;

    private int _maxValue = 15;

    public string _tag = "One";

    public int _counter = 0;

    private void Awake()
    {
        _objects = new List<Monument>();

        Create();
    }

    public Monument GetObject()
    {
        for (int i = 0; i < _maxValue; i++)
        {
            if (_counter == _maxValue)
            {
                _counter = 0;
            }

            if (!_objects[_counter].gameObject.activeInHierarchy)
            {
                _objects[_counter].gameObject.SetActive(true);

                return _objects[_counter];
            }

        }
        return null;
    }

    public void RerunToPool()
    {
        for (int i = 0; i < _maxValue; i++)
        {
            if (_objects[i].gameObject.activeInHierarchy)
            {
                _objects[i].gameObject.SetActive(false);

                return;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Monument monument))
        {

        }
    }

    private void Create()
    {
        for (int i = 0; i < _maxValue; i++)
        {
            _objects.Add(Instantiate(_prefub));

            _objects[i].gameObject.SetActive(false);

            _objects[i].tag = _tag;

            _objects[i].transform.parent = transform;
        }
    }
}
