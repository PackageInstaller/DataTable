using UnityEngine;

[CreateAssetMenu(menuName = "Raider/Vision/Vision SDF Asset", fileName = "VisionSDFAsset")]
public class VisionSDFAsset : ScriptableObject
{
	[Header("SDF Texture (usually R channel)")]
	public Texture2D sdfTexture;

	[Header("World Mapping")]
	public Vector3 centerWS = Vector3.zero;

	public Vector2 sizeXZ = new Vector2(50f, 50f);
}
