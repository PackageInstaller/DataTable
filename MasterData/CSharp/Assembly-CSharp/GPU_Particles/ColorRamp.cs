using System;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace GPU_Particles;

[Serializable]
public class ColorRamp
{
	[GradientUsage(true)]
	public Gradient Gradient;

	private Texture2D texture;

	private const int width = 1024;

	public Texture2D Texture => texture;

	public void Setup()
	{
		texture = AssetManager.Instance.NewTexture2D("ColorRamp-setup", 1024, 1, TextureFormat.RGBAFloat);
		texture.filterMode = FilterMode.Bilinear;
		texture.wrapMode = TextureWrapMode.Clamp;
		Update();
	}

	public void Update()
	{
		if (!texture)
		{
			Setup();
		}
		Color[] array = new Color[1024];
		for (int i = 0; i < 1024; i++)
		{
			float time = (float)i / 1024f;
			array[i] = Gradient.Evaluate(time);
		}
		texture.SetPixels(array);
		texture.Apply();
	}

	private void OnDisable()
	{
		AssetManager.Instance.DestroyNewAsset(texture);
	}

	private void OnDestroy()
	{
		AssetManager.Instance.DestroyNewAsset(texture);
	}
}
