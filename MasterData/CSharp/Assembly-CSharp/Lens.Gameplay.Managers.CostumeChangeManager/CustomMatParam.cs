using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class CustomMatParam
{
	public NewMatParamConfigSO.ChangeColorType colorType;

	public List<string> rendererNames = new List<string>();

	public CustomMaterial[] customMaterials;

	public CustomColor[] customColors;

	public CustomFloat[] customFloats;

	public CustomKeyWord[] customKeywords;

	public CustomTex[] customTextures;

	public CustomEnum[] customEnums;

	public void Set(NewMatParamConfigSO.ChangeColorType colorType)
	{
		this.colorType = colorType;
		rendererNames = new List<string>();
		NewMatParamConfigSO.MatParamTemplate matParamTemplate = NewPreColorConfig.config.preColorDatas.Find((NewMatParamConfigSO.MatParamTemplate p) => p.colorType == colorType);
		if (matParamTemplate == null)
		{
			customMaterials = new CustomMaterial[0];
			customColors = new CustomColor[0];
			customFloats = new CustomFloat[0];
			customKeywords = new CustomKeyWord[0];
			customTextures = new CustomTex[0];
			customEnums = new CustomEnum[0];
			return;
		}
		int count = matParamTemplate.materialParamList.Count;
		int count2 = matParamTemplate.colorParamList.Count;
		int num = matParamTemplate.floatParamList.Count + matParamTemplate.sliderParamList.Count;
		int count3 = matParamTemplate.keywordParamList.Count;
		int count4 = matParamTemplate.textureParamList.Count;
		int count5 = matParamTemplate.enumParamList.Count;
		customMaterials = new CustomMaterial[count];
		customColors = new CustomColor[count2];
		customFloats = new CustomFloat[num];
		customKeywords = new CustomKeyWord[count3];
		customTextures = new CustomTex[count4];
		customEnums = new CustomEnum[count5];
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		foreach (NewMatParamConfigSO.MaterialParam materialParam in matParamTemplate.materialParamList)
		{
			customMaterials[num2++] = new CustomMaterial
			{
				partType = materialParam.partType,
				key = materialParam.key,
				value = materialParam.defaultValue,
				isBlock = materialParam.isBlock
			};
		}
		foreach (NewMatParamConfigSO.EnumParam enumParam in matParamTemplate.enumParamList)
		{
			customEnums[num7++] = new CustomEnum
			{
				partType = enumParam.partType,
				key = enumParam.key,
				enumNames = enumParam.enumNames,
				enumInts = enumParam.enumInts,
				selectValue = enumParam.defaultIndex,
				isBlock = enumParam.isBlock
			};
		}
		foreach (NewMatParamConfigSO.ColorParam colorParam in matParamTemplate.colorParamList)
		{
			customColors[num3++] = new CustomColor
			{
				partType = colorParam.partType,
				key = colorParam.key,
				value = colorParam.defaultValue,
				isHDRColor = colorParam.isHDRColor,
				isBlock = colorParam.isBlock
			};
		}
		foreach (NewMatParamConfigSO.FloatParam floatParam in matParamTemplate.floatParamList)
		{
			customFloats[num4++] = new CustomFloat
			{
				partType = floatParam.partType,
				key = floatParam.key,
				value = floatParam.defaultValue,
				isBlock = floatParam.isBlock
			};
		}
		foreach (NewMatParamConfigSO.KeywordParam keywordParam in matParamTemplate.keywordParamList)
		{
			customKeywords[num5++] = new CustomKeyWord
			{
				partType = keywordParam.partType,
				key = keywordParam.key,
				value = keywordParam.defaultValue,
				isBlock = keywordParam.isBlock
			};
		}
		foreach (NewMatParamConfigSO.TextureParam textureParam in matParamTemplate.textureParamList)
		{
			customTextures[num6++] = new CustomTex
			{
				partType = textureParam.partType,
				key = textureParam.key,
				value = textureParam.defaultValue,
				isBlock = textureParam.isBlock
			};
		}
		foreach (NewMatParamConfigSO.SliderParam sliderParam in matParamTemplate.sliderParamList)
		{
			customFloats[num4++] = new CustomFloat
			{
				partType = sliderParam.partType,
				key = sliderParam.key,
				value = sliderParam.defaultValue,
				isBlock = sliderParam.isBlock
			};
		}
	}
}
