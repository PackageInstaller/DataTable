using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantCellData : ScriptableObject
{
	public Dictionary<Vector2Int, PlantCullingData> plantCullingDatas;

	public List<Vector2Int> keyList;

	public List<PlantCullingData> valueList;

	private const float _GlobalDensityCulling = 0.5f;

	public void OnBeforeSerialize(bool toMobile = false, float densityCulling = -1f)
	{
		if (keyList == null)
		{
			keyList = new List<Vector2Int>();
		}
		if (valueList == null)
		{
			valueList = new List<PlantCullingData>();
		}
		keyList.Clear();
		valueList.Clear();
		densityCulling = ((densityCulling >= -0.5f) ? densityCulling : 0.5f);
		foreach (KeyValuePair<Vector2Int, PlantCullingData> plantCullingData in plantCullingDatas)
		{
			keyList.Add(plantCullingData.Key);
			valueList.Add(plantCullingData.Value);
			if (!toMobile || plantCullingData.Value.bundles == null)
			{
				continue;
			}
			List<UnitBundle> bundles = plantCullingData.Value.bundles;
			for (int i = 0; i < bundles.Count; i++)
			{
				UnitBundle value = bundles.get_Item(i);
				if (value.units == null || value.units.Count <= 0)
				{
					continue;
				}
				if (densityCulling > 0.001f)
				{
					List<MobileUnit> list = new List<MobileUnit>(value.units.Count);
					for (int j = 0; j < value.units.Count; j++)
					{
						if ((int)((float)j * densityCulling) == (int)((float)(j + 1) * densityCulling))
						{
							list.Add(MobileUnit.FromUnit(value.units.get_Item(j)));
						}
					}
					value.mobileUnits = list.ToArray();
				}
				else
				{
					value.mobileUnits = new MobileUnit[value.units.Count];
					for (int k = 0; k < value.units.Count; k++)
					{
						value.mobileUnits[k] = MobileUnit.FromUnit(value.units.get_Item(k));
					}
				}
				value.units = null;
				bundles.set_Item(i, value);
			}
		}
	}

	public void OnAfterDeserialize()
	{
		if (plantCullingDatas == null)
		{
			plantCullingDatas = new Dictionary<Vector2Int, PlantCullingData>();
		}
		if (keyList != null)
		{
			plantCullingDatas.Clear();
			for (int i = 0; i < keyList.Count; i++)
			{
				plantCullingDatas.set_Item(keyList.get_Item(i), valueList.get_Item(i));
			}
		}
	}

	public void ToBinary(BinaryWriter bw)
	{
		int count = plantCullingDatas.Count;
		bw.Write(count);
		foreach (KeyValuePair<Vector2Int, PlantCullingData> plantCullingData in plantCullingDatas)
		{
			bw.Write(plantCullingData.Key.x);
			bw.Write(plantCullingData.Key.y);
			plantCullingData.Value.ToBinary(bw);
		}
	}

	public void FromBinary(BinaryReader br)
	{
		int num = br.ReadInt32();
		if (num <= 0)
		{
			plantCullingDatas = new Dictionary<Vector2Int, PlantCullingData>();
			return;
		}
		plantCullingDatas = new Dictionary<Vector2Int, PlantCullingData>(num);
		for (int i = 0; i < num; i++)
		{
			Vector2Int key = new Vector2Int(br.ReadInt32(), br.ReadInt32());
			PlantCullingData value = PlantCullingData.FromBinary(br);
			plantCullingDatas.set_Item(key, value);
		}
	}

	public void Dispose()
	{
		foreach (KeyValuePair<Vector2Int, PlantCullingData> plantCullingData in plantCullingDatas)
		{
			plantCullingData.Value.Dispose();
		}
		plantCullingDatas.Clear();
	}

	public static PlantCellData FromBinary(byte[] data)
	{
		PlantCellData plantCellData = ScriptableObject.CreateInstance<PlantCellData>();
		using MemoryStream input = new MemoryStream(data);
		using BinaryReader br = new BinaryReader(input);
		plantCellData.FromBinary(br);
		return plantCellData;
	}

	public static PlantCellData FromBinary(TextAsset ta)
	{
		PlantCellData plantCellData = ScriptableObject.CreateInstance<PlantCellData>();
		using MemoryStream input = new MemoryStream(ta.bytes);
		using BinaryReader br = new BinaryReader(input);
		plantCellData.FromBinary(br);
		return plantCellData;
	}

	public void CopyFrom(PlantCellData other)
	{
		if (other.plantCullingDatas == null)
		{
			return;
		}
		plantCullingDatas = new Dictionary<Vector2Int, PlantCullingData>(other.plantCullingDatas.Count);
		foreach (KeyValuePair<Vector2Int, PlantCullingData> plantCullingData in other.plantCullingDatas)
		{
			PlantCullingData value = default;
			value.CopyFrom(plantCullingData.Value);
			plantCullingDatas.Add(plantCullingData.Key, value);
		}
	}
}
