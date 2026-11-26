using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class ExpressionPresetAsset : ScriptableObject
{
	[Serializable]
	public class BlendShapeData
	{
		public string rendererName;

		public string blendShapeName;

		public int blendShapeIndex;

		public float weight;
	}

	[Serializable]
	public class TextureData
	{
		public string propertyName;

		public string displayName;

		public Texture texture;

		public Vector2 tiling = Vector2.one;

		public Vector2 offset = Vector2.zero;

		public int index;

		[Range(-0.2f, 0f)]
		public float depthOffset = -0.05f;

		[Range(-180f, 180f)]
		public float rotate;

		[Range(0f, 2f)]
		public float scaleBottom = 1f;

		[Range(0f, 2f)]
		public float scaleLeft = 1f;

		[Range(0f, 2f)]
		public float scaleRight = 1f;

		[Range(0f, 2f)]
		public float scaleTop = 1f;

		[Range(-0.5f, 0.5f)]
		public float translateX;

		[Range(-0.5f, 0.5f)]
		public float translateY;

		[Range(0f, 1f)]
		public float transparency = 1f;
	}

	public enum MatExprTargetType
	{
		Eye,
		Head
	}

	public enum ExpressionMaskChannel
	{
		R,
		G,
		B,
		A
	}

	[Serializable]
	public class MaterialExpressionData
	{
		public string rendererName = "mesh_eye";

		public int materialIndex;

		public MatExprTargetType targetType;

		public Texture highLightTex3;

		public float expressionScale3 = 1f;

		public float rotateAngle3;

		public float expressionIntensity = 1f;

		public float layer3Mode;

		public bool enableExpressionColorMask;

		public ExpressionMaskChannel expressionMaskChannel;

		public float expressionMaskIntensity;

		public Color expressionMaskColor = Color.white;
	}

	[Serializable]
	public class ExpressionData
	{
		public string rendererName;

		public int materialIndex;

		public List<TextureData> textureParams = new List<TextureData>();

		public List<MaterialExpressionData> materialExpressionParams = new List<MaterialExpressionData>();
	}

	[Serializable]
	public class PresetEntry
	{
		public string presetName = "默认";

		public Texture2D screenshot;

		public List<string> blendShapeRendererNames = new List<string>();

		public string headRendererName;

		public string eyelashRendererName;

		public List<BlendShapeData> blendShapeDataList = new List<BlendShapeData>();

		public List<ExpressionData> expressionDataList = new List<ExpressionData>();

		public List<MaterialExpressionData> materialExpressionDataList = new List<MaterialExpressionData>();
	}

	public List<PresetEntry> presets = new List<PresetEntry>();

	public string[] GetPresetNames()
	{
		string[] array = new string[presets.Count];
		for (int i = 0; i < presets.Count; i++)
		{
			array[i] = (string.IsNullOrEmpty(presets.get_Item(i).presetName) ? $"配置 {i}" : presets.get_Item(i).presetName);
		}
		return array;
	}
}
