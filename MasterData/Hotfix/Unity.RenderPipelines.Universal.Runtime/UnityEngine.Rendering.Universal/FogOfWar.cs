using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Fog Of War")]
public sealed class FogOfWar : VolumeComponent, IPostProcessComponent
{
	[HideInInspector]
	public Color fogColor = new Color(0f, 0f, 0f, 1f);

	[HideInInspector]
	public float exploredFogFactor = 0.3f;

	[HideInInspector]
	public Vector4 mapParams = new Vector4(0f, 0f, 0f, 0f);

	[HideInInspector]
	public int blurIteration = 1;

	[HideInInspector]
	public float blurOffset;

	[HideInInspector]
	public Texture2D fowMaskTexture;

	[HideInInspector]
	public Texture2D fowFullMaskTexture;

	[HideInInspector]
	public bool needRenderFullMap;

	[HideInInspector]
	public RenderTargetIdentifier miniMapRTId;

	[HideInInspector]
	public RenderTargetIdentifier fullMapRTId;

	[HideInInspector]
	public bool renderSceneFogOfWar = true;

	[HideInInspector]
	public bool renderMiniMapFogOfWar = true;

	[HideInInspector]
	public Vector2 miniMapMaskTextureSize;

	public bool IsActive()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ != checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
