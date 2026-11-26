using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTemplateValueTable : TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>
{
	private static readonly Dictionary<int, int> PetFactorIndex = new Dictionary<int, int>
	{
		{ 1, 10000 },
		{ 3, 10000 },
		{ 4, 10000 },
		{ 5, 10000 },
		{ 201, 10000 },
		{ 229, 10000 },
		{ 230, 10000 }
	};

	private const int PetNormalGrowthBaseId = 5001000;

	private const int PetKiboArenaGrowthBaseId = 5002000;

	protected override string tableName => "template_value";

	protected override string fingerprint => "35f300f38edef18ebcc779a601462700";

	public static float Integrate(double value)
	{
		return (float)Math.Floor(Math.Floor(value * 10000.0 + 0.5) / 10000.0);
	}

	public static Dictionary<int, float> GetPetConfigAtt(int configId, int level, bool isKiboArena)
	{
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		TDTemplateValue data = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(configId);
		if (isKiboArena)
		{
			data = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDPetTable, TDPet, int>.GetData(configId).kiboArenaBaseTemplateID);
		}
		if (data.rowOffset == 0)
		{
			return dictionary;
		}
		TDTemplateValue data2 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(GetPetGrowthId(level, isKiboArena));
		if (data2.rowOffset == 0)
		{
			return dictionary;
		}
		Dictionary<int, float> baseAttribute = data.GetBaseAttribute();
		Dictionary<int, float> baseAttribute2 = data2.GetBaseAttribute();
		if (baseAttribute == null || baseAttribute2 == null)
		{
			return dictionary;
		}
		foreach (KeyValuePair<int, float> item in baseAttribute)
		{
			int key = item.Key;
			float value = item.Value;
			if (baseAttribute2.TryGetValue(key, out var value2))
			{
				float value3 = ((!PetFactorIndex.TryGetValue(key, out var value4)) ? ((float)((double)value * (double)value2)) : ((float)((double)value * (double)value2 / (double)value4)));
				dictionary.set_Item(key, value3);
			}
		}
		return dictionary;
	}

	public static int GetPetGrowthId(int level, bool isKiboArena)
	{
		return (isKiboArena ? 5002000 : 5001000) + level;
	}

	public static bool IsPetFactorAttr(int attrId)
	{
		return PetFactorIndex.ContainsKey(attrId);
	}

	protected override void ClearExtend()
	{
	}

	protected override TDTemplateValue OnGenData(TDTemplateValue data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "baseAttribute", 1 }
		};
	}
}
