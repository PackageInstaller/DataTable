using System;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class BodyBoneAssetItem : AssetItem
{
	public string raceType;

	public AssetOperation handle;

	public BodyBoneAssetItem(string name, BodyBoneAsset asset)
		: base(name, asset)
	{
		m_Item = asset;
		raceType = asset.raceType;
	}

	public override UnityEngine.Object GetItem()
	{
		if (m_Item == null && Define.projectType == EProjectType.Bundle)
		{
			handle = AssetManager.Instance.LoadAssetSync<BodyBoneAsset>(addressablePath, EAssetOperationModule.Battle);
			m_Item = handle.GetAsset<BodyBoneAsset>();
		}
		return m_Item;
	}

	public void ReleaseItem()
	{
		if (handle.IsValid)
		{
			handle.Dispose();
			m_Item = null;
		}
	}
}
