using System.Collections.Generic;
using System.IO;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class WPPlantCellData
{
	public List<WPCellGroupEntry> groups;

	private const float _GlobalDensityCulling = 0.5f;

	public void OnBeforeSerialize(bool toMobile = false, float densityCulling = -1f)
	{
		densityCulling = ((densityCulling >= -0.5f) ? densityCulling : 0.5f);
		if (groups == null)
		{
			return;
		}
		for (int i = 0; i < groups.Count; i++)
		{
			if (!toMobile)
			{
				continue;
			}
			WPCellGroupEntry value = groups.get_Item(i);
			UnitBundle bundle = value.bundle;
			if (bundle.units == null || bundle.units.Count <= 0)
			{
				continue;
			}
			if (densityCulling > 0.001f)
			{
				List<MobileUnit> list = new List<MobileUnit>(bundle.units.Count);
				for (int j = 0; j < bundle.units.Count; j++)
				{
					if ((int)((float)j * densityCulling) == (int)((float)(j + 1) * densityCulling))
					{
						list.Add(MobileUnit.FromUnit(bundle.units.get_Item(j)));
					}
				}
				bundle.mobileUnits = list.ToArray();
			}
			else
			{
				bundle.mobileUnits = new MobileUnit[bundle.units.Count];
				for (int k = 0; k < bundle.units.Count; k++)
				{
					bundle.mobileUnits[k] = MobileUnit.FromUnit(bundle.units.get_Item(k));
				}
			}
			bundle.units = null;
			value.bundle = bundle;
			groups.set_Item(i, value);
		}
	}

	public void ToBinary(BinaryWriter bw)
	{
		int value = groups?.Count ?? 0;
		bw.Write(value);
		if (groups == null)
		{
			return;
		}
		foreach (WPCellGroupEntry group in groups)
		{
			bw.Write(group.groupIndex);
			UnitBundle bundle = group.bundle;
			bundle.ToBinary(bw);
		}
	}

	public static WPPlantCellData FromBinary(BinaryReader br)
	{
		int num = br.ReadInt32();
		WPPlantCellData wPPlantCellData = new WPPlantCellData
		{
			groups = new List<WPCellGroupEntry>(num)
		};
		for (int i = 0; i < num; i++)
		{
			WPCellGroupEntry item = new WPCellGroupEntry
			{
				groupIndex = br.ReadInt32(),
				bundle = UnitBundle.FromBinary(br)
			};
			wPPlantCellData.groups.Add(item);
		}
		return wPPlantCellData;
	}

	public static WPPlantCellData FromBinary(byte[] data)
	{
		using MemoryStream input = new MemoryStream(data);
		using BinaryReader br = new BinaryReader(input);
		return FromBinary(br);
	}

	public void Dispose()
	{
		if (groups == null)
		{
			return;
		}
		foreach (WPCellGroupEntry group in groups)
		{
			group.bundle.Dispose();
		}
		groups.Clear();
	}
}
