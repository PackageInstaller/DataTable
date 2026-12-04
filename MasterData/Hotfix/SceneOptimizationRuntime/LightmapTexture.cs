using System;
using UnityEngine;

[Serializable]
public class LightmapTexture
{
	[SerializeField]
	private Texture2D lightmapColor;

	[SerializeField]
	private Texture2D shadowMask;

	[SerializeField]
	private Texture2D lightDir;

	public LightmapTexture(Texture2D lightmapColor, Texture2D shadowMask, Texture2D lightDir)
	{
		this.lightmapColor = lightmapColor;
		this.shadowMask = shadowMask;
		this.lightDir = lightDir;
	}

	public static explicit operator LightmapData(LightmapTexture obj)
	{
		return new LightmapData
		{
			lightmapColor = obj.lightmapColor,
			shadowMask = obj.shadowMask,
			lightmapDir = obj.lightDir
		};
	}
}
