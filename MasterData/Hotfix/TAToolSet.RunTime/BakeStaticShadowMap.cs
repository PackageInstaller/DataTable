using UnityEngine;

public class BakeStaticShadowMap : ScriptableObject
{
	[SerializeField]
	public Texture2D staticShadowMap;

	[SerializeField]
	public Matrix4x4 worldToLightVP;
}
