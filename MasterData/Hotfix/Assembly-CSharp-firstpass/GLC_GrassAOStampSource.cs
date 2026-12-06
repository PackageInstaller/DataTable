using UnityEngine;

[DisallowMultipleComponent]
public class GLC_GrassAOStampSource : MonoBehaviour
{
	public bool OverrideRadius;

	[Min(0.01f)]
	public float Radius = 0.75f;

	public bool OverrideStrength;

	[Range(0f, 1f)]
	public float Strength = 0.35f;

	public bool OverrideFalloff;

	[Min(0.1f)]
	public float Falloff = 1.8f;

	public bool OverrideCenterXZ;

	public Vector2 CenterOffsetXZ = Vector2.zero;
}
