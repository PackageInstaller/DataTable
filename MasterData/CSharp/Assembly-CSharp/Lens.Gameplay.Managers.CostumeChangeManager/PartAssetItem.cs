using System;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class PartAssetItem : AssetItem
{
	public PartAsset.PartType partType;

	public string partName;

	public PartAsset.LodLv lodLv;

	public PartAssetItem(PartAsset partAsset)
		: base(partAsset.partName, partAsset)
	{
		partType = partAsset.partType;
		partName = partAsset.partName;
		lodLv = partAsset.lodLv;
	}

	public PartAssetItem(PartAsset.PartType partType, string partName, PartAsset.LodLv lodLv, string path)
	{
	}

	public override UnityEngine.Object GetItem()
	{
		if (m_Item == null)
		{
			_ = Define.projectType;
			_ = 1;
		}
		return m_Item;
	}
}
