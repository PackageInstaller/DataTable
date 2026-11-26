using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class AvatarMaterial : ScriptableObject
{
	[Serializable]
	public class ShaderParms
	{
		public string ParameterName;

		public string ColorName;
	}

	public enum CompressionSettings
	{
		None,
		Fast,
		HighQuality
	}

	public enum MaterialType
	{
		Atlas = 1,
		NoAtlas = 2,
		UseExistingTexture = 4
	}

	public enum ChannelType
	{
		Texture,
		NormalMap,
		MaterialColor,
		TintedTexture,
		DiffuseTexture,
		DetailNormalMap
	}

	[Serializable]
	public struct MaterialChannel
	{
		public ChannelType channelType;

		public RenderTextureFormat textureFormat;

		public string materialPropertyName;

		public string sourceTextureName;

		public CompressionSettings Compression;

		public TextureWrapMode wrapMode;

		[Range(1f, 128f)]
		public int DownSample;

		public bool ConvertRenderTexture;

		public bool NonShaderTexture;
	}

	public bool translateSRP;

	public Material material;

	public MaterialType materialType = MaterialType.Atlas;

	public MaterialChannel[] channels;

	[Range(-2f, 2f)]
	public float MipMapBias;

	[Range(1f, 16f)]
	public int AnisoLevel = 1;

	public FilterMode MatFilterMode = FilterMode.Bilinear;

	public CompressionSettings Compression;

	[Tooltip("Shader parms can be used to pass colors to shaders. Each entry represents a parameter name and a color name. If neither exists, it is ignored.")]
	public ShaderParms[] shaderParms;

	[Tooltip("If this is checked, the currently assigned color will be used as the background color so edges aren't darkened.")]
	public bool MaskWithCurrentColor;

	[Tooltip("The current color is multiplied by this color to determine the masking color when 'MaskWithCurrentColor' is checked.")]
	public Color maskMultiplier = Color.white;

	private static Color[] ChannelBackground = new Color[6]
	{
		new Color(0f, 0f, 0f, 0f),
		Color.grey,
		new Color(0f, 0f, 0f, 0f),
		new Color(0f, 0f, 0f, 0f),
		new Color(0f, 0f, 0f, 0f),
		new Color(0f, 0f, 0f, 0f)
	};

	public bool IsEmpty
	{
		get
		{
			if (channels == null)
			{
				return true;
			}
			return channels.Length == 0;
		}
	}

	public static Color GetBackgroundColor(ChannelType channelType)
	{
		return ChannelBackground[(int)channelType];
	}

	public bool IsProcedural()
	{
		return false;
	}

	public bool Equals(AvatarMaterial material)
	{
		if (name == material.name)
		{
			return true;
		}
		return false;
	}
}
