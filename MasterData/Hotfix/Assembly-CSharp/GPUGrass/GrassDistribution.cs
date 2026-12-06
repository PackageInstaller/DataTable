using UnityEngine;

namespace GPUGrass;

public class GrassDistribution : ScriptableObject
{
	public float sphereRadius = 1f;

	public string[] grassBrushes;

	public GrassSphere[] grassSpheres;

	public Bounds bounds;
}
