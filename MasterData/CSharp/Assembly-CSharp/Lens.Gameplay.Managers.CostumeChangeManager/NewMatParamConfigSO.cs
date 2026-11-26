using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class NewMatParamConfigSO : ScriptableObject
{
	[Serializable]
	public class MatParamTemplate
	{
		public ChangeColorType colorType;

		public List<MaterialParam> materialParamList = new List<MaterialParam>();

		public List<TextureParam> textureParamList = new List<TextureParam>();

		public List<KeywordParam> keywordParamList = new List<KeywordParam>();

		public List<ColorParam> colorParamList = new List<ColorParam>();

		public List<FloatParam> floatParamList = new List<FloatParam>();

		public List<SliderParam> sliderParamList = new List<SliderParam>();

		public List<EnumParam> enumParamList = new List<EnumParam>();
	}

	[Serializable]
	public class Param
	{
		[PartFlags]
		public PartAsset.PartType partType;

		public string key;

		public string propertyName;

		public bool editable = true;

		public bool isBlock = true;
	}

	[Serializable]
	public class MaterialParam : Param
	{
		public Material defaultValue;
	}

	[Serializable]
	public class SliderParam : Param
	{
		public float min;

		public float max;

		public float defaultValue;
	}

	[Serializable]
	public class FloatParam : Param
	{
		public float defaultValue;
	}

	[Serializable]
	public class ColorParam : Param
	{
		public Color defaultValue;

		public bool isHDRColor;
	}

	[Serializable]
	public class HDRColorParam : Param
	{
		[ColorUsage(true, true)]
		public Color defaultValue;
	}

	[Serializable]
	public class KeywordParam : Param
	{
		public bool defaultValue;
	}

	[Serializable]
	public class TextureParam : Param
	{
		public Texture defaultValue;
	}

	[Serializable]
	public class EnumParam : Param
	{
		public string[] enumNames;

		public int[] enumInts;

		public int defaultIndex;
	}

	public enum ChangeColorType
	{
		face,
		cloth,
		hair,
		eye,
		skin,
		eyebrow,
		head,
		newHair,
		hairdress,
		newSkin,
		kibo,
		kiboEye,
		tail,
		animear,
		headdress,
		effect,
		beard,
		starColor
	}

	public List<MatParamTemplate> preColorDatas = new List<MatParamTemplate>();
}
