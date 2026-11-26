using System;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MatParamAssetItem : AssetItem
{
	protected AssetOperation handle;

	public string name => m_Name;

	public MatParamAssetItem(string name, MatParamAsset asset)
		: base(name, asset)
	{
	}

	public override UnityEngine.Object GetItem()
	{
		if (m_Item == null && Define.projectType == EProjectType.Bundle)
		{
			if (handle.IsNull() && handle.IsValid)
			{
				m_Item = handle.GetAsset<MatParamAsset>();
			}
			else
			{
				handle = AssetManager.Instance.LoadAssetSync<MatParamAsset>(addressablePath, EAssetOperationModule.Battle);
				if (handle.Success)
				{
					m_Item = handle.GetAsset<MatParamAsset>();
				}
			}
		}
		return m_Item;
	}

	public override void UpdateItem(UnityEngine.Object asset)
	{
	}

	public override void Dispose()
	{
		if (!handle.IsNull() && handle.IsValid)
		{
			handle.Dispose();
		}
	}
}
