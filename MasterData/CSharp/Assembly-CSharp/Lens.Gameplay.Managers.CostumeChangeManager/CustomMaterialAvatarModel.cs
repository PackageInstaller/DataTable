using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class CustomMaterialAvatarModel : AvatarModelBase
{
	public Dictionary<string, MatParamAssetData> m_matParamAssetDict = new Dictionary<string, MatParamAssetData>();

	public Dictionary<int, MatParamAssetData> m_eyeMatParamAssetDict = new Dictionary<int, MatParamAssetData>();

	public Dictionary<PartAsset.PartType, List<CustomBase>> m_dict = new Dictionary<PartAsset.PartType, List<CustomBase>>();

	public Dictionary<int, List<CustomBase>> m_eyeDict = new Dictionary<int, List<CustomBase>>();

	private int m_tempPartType;

	private int m_tempPartIndex;

	public override string modelName => "MaterialAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Material;

	public MaterialSerializeData materialData => sData.material;

	public override void OnInitialize()
	{
		UpdateMatParamDict();
	}

	public override void OnDestroy()
	{
	}

	public void AddMatParamAsset(CustomMatParamAsset matParamAsset)
	{
		materialData.matParamAsset = matParamAsset;
		UpdateMatParamDict();
	}

	public void AddCustomMatParamAsset(string matAssetName)
	{
		if (!string.IsNullOrEmpty(matAssetName) && !m_matParamAssetDict.ContainsKey(matAssetName))
		{
			m_matParamAssetDict.Add(matAssetName, new MatParamAssetData(matAssetName));
		}
	}

	public void AddCustomMatParamAssetWithOverrideColor(string matAssetName, IReadOnlyList<Color> colorIds)
	{
		AddCustomMatParamAsset(matAssetName);
		CustomMatParam matParam = m_matParamAssetDict.get_Item(matAssetName).GetMatParam();
		if (matParam == null || matParam.customColors == null || matParam.customColors.Length < colorIds.Count)
		{
			MJLog.LogError("颜色数据问题，需要建新号");
			return;
		}
		for (int i = 0; i < colorIds.Count; i++)
		{
			matParam.customColors[i].value = colorIds.get_Item(i);
		}
	}

	public void AddCustomMatParamAssetWithOverrideFloat(string matAssetName, IReadOnlyList<float> floatIds)
	{
		AddCustomMatParamAsset(matAssetName);
		CustomMatParam matParam = m_matParamAssetDict.get_Item(matAssetName).GetMatParam();
		if (matParam == null || matParam.customFloats == null || matParam.customFloats.Length < floatIds.Count)
		{
			MJLog.LogError("颜色数据问题，需要建新号");
			return;
		}
		for (int i = 0; i < floatIds.Count; i++)
		{
			matParam.customFloats[i + 1].value = floatIds.get_Item(i);
		}
	}

	public void AddCustomMatParamAssetWithOverrideKV<T>(string matAssetName, string key, T value)
	{
		AddCustomMatParamAsset(matAssetName);
		CustomMatParam matParam = m_matParamAssetDict.get_Item(matAssetName).GetMatParam();
		if (matParam == null)
		{
			MJLog.LogError("颜色数据问题，需要建新号");
		}
		else
		{
			OverrideMatParamKV(matParam, key, value);
		}
	}

	private static void OverrideMatParamKV<T>(CustomMatParam matParam, string key, T value)
	{
		if (value is float value2)
		{
			if (matParam.customFloats == null)
			{
				return;
			}
			for (int i = 0; i < matParam.customFloats.Length; i++)
			{
				if (matParam.customFloats[i].key == key)
				{
					matParam.customFloats[i].value = value2;
				}
			}
		}
		if (value is Color value3)
		{
			if (matParam.customColors == null)
			{
				return;
			}
			for (int j = 0; j < matParam.customColors.Length; j++)
			{
				if (matParam.customColors[j].key == key)
				{
					matParam.customColors[j].value = value3;
				}
			}
		}
		if (value is bool value4)
		{
			if (matParam.customKeywords == null)
			{
				return;
			}
			for (int k = 0; k < matParam.customKeywords.Length; k++)
			{
				if (matParam.customKeywords[k].key == key)
				{
					matParam.customKeywords[k].value = value4;
				}
			}
		}
		if (value is int selectValue)
		{
			if (matParam.customEnums == null)
			{
				return;
			}
			for (int l = 0; l < matParam.customEnums.Length; l++)
			{
				if (matParam.customEnums[l].key == key)
				{
					matParam.customEnums[l].selectValue = selectValue;
				}
			}
		}
		if (!(value is Texture value5) || matParam.customTextures == null)
		{
			return;
		}
		for (int m = 0; m < matParam.customTextures.Length; m++)
		{
			if (matParam.customTextures[m].key == key)
			{
				matParam.customTextures[m].value = value5;
			}
		}
	}

	public void RemoveCustomMatParamAsset(string matAssetName)
	{
		if (m_matParamAssetDict.TryGetValue(matAssetName, out var value))
		{
			value.Dispose();
			m_matParamAssetDict.Remove(matAssetName);
		}
	}

	public void ClearCustomMatParamAsset()
	{
		foreach (MatParamAssetData value in m_matParamAssetDict.Values)
		{
			value.Dispose();
		}
		m_matParamAssetDict.Clear();
	}

	public void AddEyeMatParamAsset(string matAssetName, int eyeIndex)
	{
		if (!string.IsNullOrEmpty(matAssetName))
		{
			int key = eyeIndex - 1;
			if (!m_eyeMatParamAssetDict.ContainsKey(key))
			{
				m_eyeMatParamAssetDict.Add(key, new MatParamAssetData(matAssetName));
			}
		}
	}

	public void AddEyeMatParamAssetWithOverrideColor(string matAssetName, IReadOnlyList<int> colorIds)
	{
		int num = colorIds.Count / 2;
		AddEyeMatParamAsset(matAssetName, 1);
		OverlayOneEye(m_eyeMatParamAssetDict.get_Item(0), colorIds, 0, num);
		if (matAssetName.Contains('l'))
		{
			string matAssetName2 = matAssetName.Replace('l', 'r');
			AddEyeMatParamAsset(matAssetName2, 2);
			OverlayOneEye(m_eyeMatParamAssetDict.get_Item(1), colorIds, num, num);
		}
	}

	public bool TryGetEyeAssetColor(int eyeKey, int channel, out Color color)
	{
		color = default;
		if (m_eyeMatParamAssetDict.TryGetValue(eyeKey, out var value))
		{
			return value.TryGetAssetColor(channel, out color);
		}
		return false;
	}

	private static void OverlayOneEye(MatParamAssetData matData, IReadOnlyList<int> src, int start, int count)
	{
		matData.ResetToAsset();
		CustomMatParam matParam = matData.GetMatParam();
		if (matParam?.customColors == null)
		{
			MJLog.LogError("颜色数据问题，需要建新号");
			return;
		}
		int num = ((matParam.customColors.Length < count) ? matParam.customColors.Length : count);
		for (int i = 0; i < num; i++)
		{
			if (matParam.customColors[i] != null)
			{
				int num2 = src.get_Item(start + i);
				if (num2 >= 0)
				{
					ColorUtility.TryParseHtmlString(AvatarManager.ColorIntToString(num2), out var color);
					matParam.customColors[i].value = color;
				}
			}
		}
	}

	public void AddEyeMatParamAssetWithOverrideKV<T>(string matAssetName, string key, T value)
	{
		if (!string.IsNullOrEmpty(matAssetName))
		{
			AddEyeMatParamAssetWithOverrideKV(matAssetName, 1, key, value);
			if (matAssetName.Contains('l'))
			{
				string matAssetName2 = matAssetName.Replace('l', 'r');
				AddEyeMatParamAssetWithOverrideKV(matAssetName2, 2, key, value);
			}
		}
	}

	private void AddEyeMatParamAssetWithOverrideKV<T>(string matAssetName, int eyeIndex, string key, T value)
	{
		AddEyeMatParamAsset(matAssetName, eyeIndex);
		CustomMatParam matParam = m_eyeMatParamAssetDict.get_Item(eyeIndex - 1).GetMatParam();
		if (matParam == null)
		{
			MJLog.LogError("眼睛材质参数数据问题，需要建新号");
		}
		else
		{
			OverrideMatParamKV(matParam, key, value);
		}
	}

	public void RemoveEyeMatParamAsset(int eyeIndex)
	{
		int key = eyeIndex - 1;
		if (m_eyeMatParamAssetDict.TryGetValue(key, out var value))
		{
			value.Dispose();
			m_eyeMatParamAssetDict.Remove(key);
		}
	}

	public void ClearEyeMatParamAsset()
	{
		foreach (MatParamAssetData value in m_eyeMatParamAssetDict.Values)
		{
			value.Dispose();
		}
		m_eyeMatParamAssetDict.Clear();
	}

	public void UpdateMatParamDict()
	{
		m_dict.Clear();
		m_eyeDict.Clear();
		CustomMatParamAsset matParamAsset = materialData.matParamAsset;
		if ((bool)matParamAsset)
		{
			foreach (CustomMatParam datum in matParamAsset.data)
			{
				UpdateMatParamData(datum);
			}
		}
		foreach (MatParamAssetData value in m_matParamAssetDict.Values)
		{
			if (value.GetMatParam() == null)
			{
				MJLog.LogError("未加载到: {0} 颜色配置", value.matParamAssetName);
			}
			else
			{
				UpdateMatParamData(value.GetMatParam());
			}
		}
		foreach (KeyValuePair<int, MatParamAssetData> item in m_eyeMatParamAssetDict)
		{
			CustomMatParam matParam = item.Value.GetMatParam();
			if (matParam == null)
			{
				MJLog.LogError("未加载到: {0} 眼睛颜色配置", item.Value.matParamAssetName);
			}
			else
			{
				AddEyeParams(item.Key, matParam);
			}
		}
		MaterialMapUpdatedMessage materialMapUpdatedMessage = ClassManager.Get<MaterialMapUpdatedMessage>();
		materialMapUpdatedMessage.map = m_dict;
		materialMapUpdatedMessage.eyeMap = m_eyeDict;
		SendMessage(EAvatarEvent.MaterialMapUpdated, materialMapUpdatedMessage);
		ClassManager.Free(materialMapUpdatedMessage);
	}

	public void UpdateMatParamData(CustomMatParam matParam)
	{
		switch (matParam.colorType)
		{
		case NewMatParamConfigSO.ChangeColorType.eye:
		{
			int num = matParam.customEnums[0].selectValue;
			for (int i = 0; i < 2; i++)
			{
				num >>= 1;
				if ((num & 1) == 1)
				{
					AddEyeParams(i, matParam);
				}
			}
			break;
		}
		default:
			AddGeneralParams(matParam);
			break;
		case NewMatParamConfigSO.ChangeColorType.starColor:
			break;
		}
	}

	private void AddGeneralParams(CustomMatParam matParam)
	{
		CustomColor[] customColors = matParam.customColors;
		foreach (CustomColor src in customColors)
		{
			AddCustomBase(WithMeshNames(matParam, src));
		}
		CustomFloat[] customFloats = matParam.customFloats;
		foreach (CustomFloat src2 in customFloats)
		{
			AddCustomBase(WithMeshNames(matParam, src2));
		}
		CustomTex[] customTextures = matParam.customTextures;
		foreach (CustomTex src3 in customTextures)
		{
			AddCustomBase(WithMeshNames(matParam, src3));
		}
		CustomKeyWord[] customKeywords = matParam.customKeywords;
		foreach (CustomKeyWord src4 in customKeywords)
		{
			AddCustomBase(WithMeshNames(matParam, src4));
		}
	}

	private static CustomBase WithMeshNames(CustomMatParam matParam, CustomBase src)
	{
		if (matParam.rendererNames == null || matParam.rendererNames.Count == 0)
		{
			return src;
		}
		CustomBase customBase = src.Copy();
		customBase.rendererNames = new List<string>(matParam.rendererNames);
		return customBase;
	}

	private void AddEyeParams(int eyeIndex, CustomMatParam matParam)
	{
		CustomColor[] customColors = matParam.customColors;
		foreach (CustomColor customParam in customColors)
		{
			AddEyeDict(eyeIndex, customParam);
		}
		CustomFloat[] customFloats = matParam.customFloats;
		foreach (CustomFloat customParam2 in customFloats)
		{
			AddEyeDict(eyeIndex, customParam2);
		}
		CustomTex[] customTextures = matParam.customTextures;
		foreach (CustomTex customParam3 in customTextures)
		{
			AddEyeDict(eyeIndex, customParam3);
		}
		CustomKeyWord[] customKeywords = matParam.customKeywords;
		foreach (CustomKeyWord customParam4 in customKeywords)
		{
			AddEyeDict(eyeIndex, customParam4);
		}
	}

	private void AddCustomBase(CustomBase customBase)
	{
		m_tempPartType = (int)customBase.partType;
		m_tempPartIndex = 0;
		while (m_tempPartType > 0)
		{
			m_tempPartType >>= 1;
			m_tempPartIndex++;
			if ((m_tempPartType & 1) == 1)
			{
				AddGeneralDict((PartAsset.PartType)(1 << m_tempPartIndex), customBase);
			}
		}
	}

	private void AddGeneralDict(PartAsset.PartType partType, CustomBase customParam)
	{
		if (!m_dict.ContainsKey(partType))
		{
			m_dict.set_Item(partType, new List<CustomBase>());
		}
		m_dict.get_Item(partType).Add(customParam);
	}

	private void AddEyeDict(int eyeIndex, CustomBase customParam)
	{
		if (!m_eyeDict.ContainsKey(eyeIndex))
		{
			m_eyeDict.set_Item(eyeIndex, new List<CustomBase>());
		}
		CustomBase customBase = customParam.Copy();
		customBase.rendererNames.Clear();
		customBase.rendererNames.Add((eyeIndex == 0) ? "mesh_eyel" : "mesh_eyer");
		m_eyeDict.get_Item(eyeIndex).Add(customBase);
	}
}
