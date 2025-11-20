using System;
using UnityEngine;

public class Platform : MonoBehaviour
{
    public event Action<Platform> Releasing;
}
