using System;
using UnityEngine;

namespace SamDriver.Decal;

[Serializable]
public class DecalAsset : ScriptableObject
{
	private static int diffuseAlphaID = Shader.PropertyToID("_DiffuseAlpha");

	public Material Material;

	[SerializeField]
	private float uMin;

	[SerializeField]
	private float vMin;

	[SerializeField]
	private float uMax = 1f;

	[SerializeField]
	private float vMax = 1f;

	public Vector4 BoundsAsVector4 { get; private set; }

	public float UVWidth { get; private set; }

	public float UVHeight { get; private set; }

	public float UVWidthDividedByHeight { get; private set; }

	public bool HasAnyZeroSizedDimensions { get; private set; }

	public bool HasDiffuseAlphaTexture
	{
		get
		{
			if (Material != null)
			{
				return Material.HasProperty(diffuseAlphaID);
			}
			return false;
		}
	}

	public Texture2D diffuseAlpha
	{
		get
		{
			if (!HasDiffuseAlphaTexture)
			{
				return null;
			}
			return (Texture2D)Material.GetTexture(diffuseAlphaID);
		}
	}

	public float TexelsWidth
	{
		get
		{
			if (!HasDiffuseAlphaTexture)
			{
				return 0f;
			}
			Texture2D texture2D = (Texture2D)Material.GetTexture(diffuseAlphaID);
			return UVWidth * (float)texture2D.width;
		}
	}

	public float TexelsHeight
	{
		get
		{
			if (!HasDiffuseAlphaTexture)
			{
				return 0f;
			}
			Texture2D texture2D = (Texture2D)Material.GetTexture(diffuseAlphaID);
			return UVHeight * (float)texture2D.height;
		}
	}

	private void OnEnable()
	{
		UpdateDerivedValues();
	}

	private void OnValidate()
	{
		uMax = Mathf.Max(uMin, uMax);
		vMax = Mathf.Max(vMin, vMax);
		UpdateDerivedValues();
	}

	private void UpdateDerivedValues()
	{
		BoundsAsVector4 = new Vector4(uMin, vMin, uMax, vMax);
		UVWidth = uMax - uMin;
		UVHeight = vMax - vMin;
		UVWidthDividedByHeight = UVWidth / UVHeight;
		HasAnyZeroSizedDimensions = Mathf.Approximately(UVWidth, 0f) || Mathf.Approximately(UVHeight, 0f);
	}
}
