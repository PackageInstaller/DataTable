using UnityEngine;

public class GLC_LightColorDirectionalData : ScriptableObject
{
	public Texture2D LightColor;

	public Texture2D Directional;

	public Vector3 WorldOrigin;

	public Vector2 WorldRangeXZ;

	public float HeightMin;

	public float HeightMax;

	public bool IncludeStaticShadows;

	public float ShadowBias;

	public int LightCount;

	public int EncodingVersion = 1;

	public string[] SourceLights;
}
