using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class HighlighterRenderer
{
	public enum ClippingSource
	{
		Albedo,
		Texture
	}

	public Renderer renderer;

	public bool useCutout;

	[Range(0f, 1f)]
	public float clippingThreshold;

	public ClippingSource clippingSource;

	public Texture clipTexture;

	public List<int> submeshIndexes = new List<int>();

	public CullMode cullMode = CullMode.Back;

	public HighlighterRenderer(Renderer renderer, int numberOfSubmeshes)
	{
		this.renderer = renderer;
		for (int i = 0; i < numberOfSubmeshes; i++)
		{
			submeshIndexes.Add(i);
		}
	}

	public Texture GetClipTexture()
	{
		switch (clippingSource)
		{
		case ClippingSource.Albedo:
			if (renderer == null)
			{
				return AssetManager.Instance.NewTexture2D("OcclusionOutlineHighter", 1, 1);
			}
			return renderer.sharedMaterial.mainTexture;
		case ClippingSource.Texture:
			return clipTexture;
		default:
			return clipTexture;
		}
	}
}
