using UnityEngine;

/// <summary>
/// Static anchor planet. Acts as a tether target for the comet via Joint2D.
/// Attach to planet prefabs scattered through the level.
/// </summary>
public class Planet : MonoBehaviour
{
    [Header("Tether")]
    [Tooltip("Radius within which the comet can latch onto this planet.")]
    public float gravitationalRadius = 3f;
}
