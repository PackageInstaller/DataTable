using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/DarKov Fog Of War")]
public sealed class DarKovFogOfWar : VolumeComponent, IPostProcessComponent
{
	[HideInInspector]
	public bool renderFogOfWar = true;

	[HideInInspector]
	public Vector2 worldMin;

	[HideInInspector]
	public Vector2 worldSize;

	[HideInInspector]
	public Vector2Int maskTexSize = new Vector2Int(1024, 1024);

	[HideInInspector]
	public Color fogColor = new Color(0.1f, 0.1f, 0.1f);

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
