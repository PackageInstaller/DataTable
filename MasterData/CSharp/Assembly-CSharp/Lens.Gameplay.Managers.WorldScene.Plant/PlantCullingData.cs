using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

[Serializable]
public struct PlantCullingData
{
	public List<int> indices;

	public List<UnitBundle> bundles;

	public void Dispose()
	{
		if (bundles == null)
		{
			return;
		}
		foreach (UnitBundle bundle in bundles)
		{
			bundle.Dispose();
		}
	}

	public void ToBinary(BinaryWriter bw)
	{
		int num = Mathf.Min(indices.Count, bundles.Count);
		bw.Write(num);
		for (int i = 0; i < num; i++)
		{
			bw.Write(indices.get_Item(i));
			bundles.get_Item(i).ToBinary(bw);
		}
	}

	public static PlantCullingData FromBinary(BinaryReader br)
	{
		int num = br.ReadInt32();
		PlantCullingData result = default;
		if (num <= 0)
		{
			return result;
		}
		result.indices = new List<int>(num);
		result.bundles = new List<UnitBundle>(num);
		for (int i = 0; i < num; i++)
		{
			result.indices.Add(br.ReadInt32());
			result.bundles.Add(UnitBundle.FromBinary(br));
		}
		return result;
	}

	public void CopyFrom(PlantCullingData other)
	{
		if (other.indices != null && other.indices.Count > 0 && other.bundles.Count > 0)
		{
			int count = other.indices.Count;
			indices = new List<int>(count);
			bundles = new List<UnitBundle>(count);
			indices.AddRange(other.indices);
			count = other.bundles.Count;
			for (int i = 0; i < count; i++)
			{
				UnitBundle other2 = other.bundles.get_Item(i);
				UnitBundle item = default;
				item.CopyFrom(other2);
				bundles.Add(item);
			}
		}
	}
}
