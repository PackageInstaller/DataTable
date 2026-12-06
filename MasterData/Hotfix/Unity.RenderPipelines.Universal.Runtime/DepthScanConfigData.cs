using System;
using UnityEngine;

[Serializable]
public class DepthScanConfigData
{
	[ColorUsage(true, true)]
	public Color baseColor = new Color(0.1f, 0.1f, 0.3f, 0.95f);

	[ColorUsage(true, true)]
	public Color edgeColor = new Color(0.3f, 1.2f, 1.8f, 1f);

	[ColorUsage(true, true)]
	public Color waveFrontColor = new Color(0.3f, 1.2f, 1.8f, 1f);

	[ColorUsage(true, true)]
	public Color outOfRangeColor = new Color(0.1f, 0.1f, 0.1f, 0.1f);

	[Range(0f, 100f)]
	public float waveFrontRange = 0.01f;

	[Range(0f, 100f)]
	public float invBaseRange = 10f;

	[Range(0f, 10f)]
	public float edgeIntensity = 1f;

	[Range(0f, 10f)]
	public float waveFrontIntensity = 1f;

	[Range(0f, 10f)]
	public float patternIntensity = 1f;

	[Range(0f, 10f)]
	public float fresnelIntensity = 1f;

	public Texture2D patternTexture_R;

	public Vector4 patternTextureST = new Vector4(1f, 1f, 0f, 0f);

	public Texture2D patternMaskTexture_R;

	public Vector4 patternMaskTextureST = new Vector4(1f, 1f, 0f, 0f);

	public Vector2 patternMaskTextureOffset = new Vector2(1f, 1f);

	[Range(0f, 2f)]
	public float patternMaskTextureIntensity = 1f;

	public Texture2D edgeMaskTexture_R;

	public Vector4 edgeMaskTextureST = new Vector4(1f, 1f, 0f, 0f);

	public Vector2 edgeMaskTextureOffset = new Vector2(1f, 1f);

	[Range(0f, 2f)]
	public float edgeMaskTextureIntensity = 1f;

	public Vector2 heightFalloffRange = new Vector2(1f, 0f);

	public Vector2 edgeFalloffRange = new Vector2(0f, 1f);

	public Vector2 outterFalloffRange = new Vector2(20f, 150f);

	public Vector2 innerFalloffRange = new Vector2(20f, 5f);
}
