using System;

namespace Azur.Engine.FarShadow;

[Serializable]
public class FarShadowSettingPerScene
{
	public string scenePath;

	public float maxHeight;

	public float maxXY;

	public int targetTextureWidth;

	public FarShadowSettingPerScene()
	{
		maxHeight = 300f;
		maxXY = 2000f;
		targetTextureWidth = 2048;
	}
}
