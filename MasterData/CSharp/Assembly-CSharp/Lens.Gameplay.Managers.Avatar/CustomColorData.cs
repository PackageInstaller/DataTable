using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class CustomColorData : IEquatable<CustomColorData>
{
	public string colorName;

	public string colorType;

	[NonSerialized]
	public bool foldout;

	[NonReorderable]
	public CustomColor[] customColors;

	[NonReorderable]
	public CustomFloat[] customFloats;

	[NonReorderable]
	public CustomKeyWord[] customKeywords;

	[NonReorderable]
	public CustomTex[] customTextures;

	public void Set(string colorType)
	{
		this.colorType = colorType;
		PreColorConfigSO.PreColorTemplate preColorTemplate = PreColorConfig.config.preColorDatas.Find((PreColorConfigSO.PreColorTemplate p) => p.colorType == colorType);
		if (preColorTemplate == null)
		{
			return;
		}
		int count = preColorTemplate.paramList.FindAll((PreColorConfigSO.Param p) => p.type == PreColorConfigSO.ParamType.Color).Count;
		int count2 = preColorTemplate.paramList.FindAll((PreColorConfigSO.Param p) => p.type == PreColorConfigSO.ParamType.Float).Count;
		int count3 = preColorTemplate.paramList.FindAll((PreColorConfigSO.Param p) => p.type == PreColorConfigSO.ParamType.KeyWord).Count;
		customColors = new CustomColor[count];
		customFloats = new CustomFloat[count2];
		customKeywords = new CustomKeyWord[count3];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (PreColorConfigSO.Param param in preColorTemplate.paramList)
		{
			if (param.type == PreColorConfigSO.ParamType.Float)
			{
				customFloats[num++] = new CustomFloat
				{
					matType = param.matType,
					key = param.key,
					value = 1f
				};
			}
			else if (param.type == PreColorConfigSO.ParamType.Color)
			{
				customColors[num2++] = new CustomColor
				{
					matType = param.matType,
					key = param.key,
					value = Color.white
				};
			}
			else if (param.type == PreColorConfigSO.ParamType.KeyWord)
			{
				customKeywords[num3++] = new CustomKeyWord
				{
					matType = param.matType,
					key = param.key,
					value = true
				};
			}
		}
	}

	public CustomColorData Copy()
	{
		CustomColorData customColorData = new CustomColorData();
		customColorData.colorName = colorName;
		customColorData.colorType = colorType;
		if (customColors != null)
		{
			customColorData.customColors = new CustomColor[customColors.Length];
			for (int i = 0; i < customColors.Length; i++)
			{
				customColorData.customColors[i] = new CustomColor
				{
					matType = customColors[i].matType,
					key = customColors[i].key,
					value = customColors[i].value
				};
			}
		}
		if (customFloats != null)
		{
			customColorData.customFloats = new CustomFloat[customFloats.Length];
			for (int j = 0; j < customFloats.Length; j++)
			{
				customColorData.customFloats[j] = new CustomFloat
				{
					matType = customFloats[j].matType,
					key = customFloats[j].key,
					value = customFloats[j].value
				};
			}
		}
		if (customKeywords != null)
		{
			customColorData.customKeywords = new CustomKeyWord[customKeywords.Length];
			for (int k = 0; k < customKeywords.Length; k++)
			{
				customColorData.customKeywords[k] = new CustomKeyWord
				{
					matType = customKeywords[k].matType,
					key = customKeywords[k].key,
					value = customKeywords[k].value
				};
			}
		}
		if (customTextures != null)
		{
			customColorData.customTextures = new CustomTex[customTextures.Length];
			for (int l = 0; l < customTextures.Length; l++)
			{
				customColorData.customTextures[l] = new CustomTex
				{
					matType = customTextures[l].matType,
					key = customTextures[l].key,
					value = customTextures[l].value
				};
			}
		}
		return customColorData;
	}

	public bool Equals(CustomColorData other)
	{
		if (other == null)
		{
			return false;
		}
		if (this == other)
		{
			return true;
		}
		if (colorName == other.colorName && colorType == other.colorType && foldout == other.foldout && object.Equals(customColors, other.customColors) && object.Equals(customFloats, other.customFloats))
		{
			return object.Equals(customKeywords, other.customKeywords);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (this == obj)
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((CustomColorData)obj);
	}

	public override int GetHashCode()
	{
		return (((((((((((colorName != null) ? colorName.GetHashCode() : 0) * 397) ^ ((colorType != null) ? colorType.GetHashCode() : 0)) * 397) ^ foldout.GetHashCode()) * 397) ^ ((customColors != null) ? customColors.GetHashCode() : 0)) * 397) ^ ((customFloats != null) ? customFloats.GetHashCode() : 0)) * 397) ^ ((customKeywords != null) ? customKeywords.GetHashCode() : 0);
	}
}
