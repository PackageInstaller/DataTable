using System;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class ColorItem
{
	public string name;

	private CustomColorDataSO m_colorItem;

	public string path;

	public string guid;

	[SerializeField]
	private string addressablePath;

	private AssetOperation assetOperation;

	public ColorItem(CustomColorDataSO item)
	{
		SetItem(item);
	}

	public void SetItem(CustomColorDataSO item)
	{
		name = item.name;
	}

	public CustomColorDataSO GetItem()
	{
		if (Define.projectType != EProjectType.Editor && m_colorItem == null)
		{
			assetOperation = AssetManager.Instance.LoadAssetSync<CustomColorDataSO>(path, EAssetOperationModule.UI);
			if (assetOperation.Success)
			{
				m_colorItem = assetOperation.GetAsset<CustomColorDataSO>();
			}
		}
		return m_colorItem;
	}

	public void Release()
	{
		assetOperation.Dispose();
	}
}
