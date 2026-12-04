using UnityEngine;

[ExecuteAlways]
public class ResetShadowMask : MonoBehaviour
{
	private void Update()
	{
		LightmapData[] lightmaps = LightmapSettings.lightmaps;
		for (int i = 0; i < lightmaps.Length; i++)
		{
			lightmaps[i].shadowMask = Texture2D.whiteTexture;
		}
		LightmapSettings.lightmaps = lightmaps;
	}
}
