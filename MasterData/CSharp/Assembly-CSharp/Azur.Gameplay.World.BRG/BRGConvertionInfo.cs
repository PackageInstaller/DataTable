using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.World.BRG;

[Serializable]
public struct BRGConvertionInfo
{
	public MeshRenderer slMeshRenderer;

	public int slMeshAssetId;

	public List<int> slMatAssetIdList;

	public bool Valid
	{
		get
		{
			if (slMeshAssetId == 0 || slMatAssetIdList == null || slMatAssetIdList.Count == 0)
			{
				return false;
			}
			for (int i = 0; i < slMatAssetIdList.Count; i++)
			{
				if (slMatAssetIdList.get_Item(i) == 0)
				{
					return false;
				}
			}
			return true;
		}
	}

	public DynamicAssetHandle Prepare()
	{
		return new DynamicAssetHandle(this);
	}
}
