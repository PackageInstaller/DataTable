using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MatParamAssetData
{
	public string matParamAssetName;

	private MatParamAsset m_matParamAsset;

	private CustomMatParam m_runtimeMatParam;

	private AssetOperation m_handle;

	public CustomMatParam GetMatParam()
	{
		if (!m_runtimeMatParam.IsNull())
		{
			return m_runtimeMatParam;
		}
		return null;
	}

	public MatParamAssetData(string matParamAssetName)
	{
		this.matParamAssetName = matParamAssetName;
		LoadMatAsset();
	}

	public void LoadMatAsset()
	{
		if (!Application.isPlaying || Define.projectType != EProjectType.Bundle)
		{
			return;
		}
		string matParamItemPath = MatParamIndexer.Instance.GetMatParamItemPath(matParamAssetName);
		if (!string.IsNullOrEmpty(matParamItemPath))
		{
			m_handle = AssetManager.Instance.LoadAssetSync<MatParamAsset>(matParamItemPath, EAssetOperationModule.Battle);
			if (m_handle.Success)
			{
				UpdateMatParamAsset(m_handle.GetAsset<MatParamAsset>());
			}
		}
	}

	public void UpdateMatParamAsset(MatParamAsset matParamAsset)
	{
		m_matParamAsset = matParamAsset;
		m_runtimeMatParam = CloneMatParam(m_matParamAsset?.data);
	}

	public void ResetToAsset()
	{
		m_runtimeMatParam = CloneMatParam(m_matParamAsset?.data);
	}

	public bool TryGetAssetColor(int channel, out Color color)
	{
		if (TryGetColor(m_runtimeMatParam?.customColors, channel, out color))
		{
			return true;
		}
		return TryGetColor(m_matParamAsset?.data?.customColors, channel, out color);
	}

	private static bool TryGetColor(CustomColor[] colors, int channel, out Color color)
	{
		color = default;
		if (colors == null || channel < 0 || channel >= colors.Length || colors[channel] == null)
		{
			return false;
		}
		color = colors[channel].value;
		return true;
	}

	private static T[] CloneArray<T>(T[] source) where T : CustomBase
	{
		if (source == null)
		{
			return null;
		}
		T[] array = new T[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = source[i]?.Copy() as T;
		}
		return array;
	}

	private static CustomMatParam CloneMatParam(CustomMatParam source)
	{
		if (source.IsNull())
		{
			return null;
		}
		return new CustomMatParam
		{
			colorType = source.colorType,
			rendererNames = ((source.rendererNames == null) ? new List<string>() : new List<string>(source.rendererNames)),
			customMaterials = CloneArray(source.customMaterials),
			customColors = CloneArray(source.customColors),
			customFloats = CloneArray(source.customFloats),
			customKeywords = CloneArray(source.customKeywords),
			customTextures = CloneArray(source.customTextures),
			customEnums = CloneArray(source.customEnums)
		};
	}

	public void Dispose()
	{
		m_handle.Dispose();
		m_handle = default;
		m_runtimeMatParam = null;
	}
}
