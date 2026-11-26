using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDColorFormulaTable : TDBaseTable<TDColorFormulaTable, TDColorFormula, int>
{
	protected override string tableName => "color_formula";

	protected override string fingerprint => "50cbb93f44fffa2b3f469723d2231118";

	public static List<string> GetPresetColors(int presetId, int type = -1)
	{
		List<string> list = new List<string>(4);
		TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(presetId);
		if (type == 3)
		{
			return new List<string> { data.color1, data.color2, data.color3, data.color4 };
		}
		if (data.color1 != "")
		{
			list.Add(data.color1);
		}
		if (data.color2 != "")
		{
			list.Add(data.color2);
		}
		if (data.color3 != "")
		{
			list.Add(data.color3);
		}
		if (data.color4 != "")
		{
			list.Add(data.color4);
		}
		if (data.color5 != "")
		{
			list.Add(data.color5);
		}
		return list;
	}

	public static List<int> GetFormularListBySexAndType(int modType, int sex)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDColorFormula> item in TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance())
		{
			if (item.Value.part == modType && item.Value.sex == sex)
			{
				list.Add(item.Value.id);
			}
		}
		return list;
	}

	public static int GetDefaultColorFormulaId(int modType, int sex)
	{
		foreach (KeyValuePair<int, TDColorFormula> item in TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance())
		{
			if (item.Value.part == modType && item.Value.sex == sex)
			{
				return item.Value.id;
			}
		}
		return -1;
	}

	public static List<int> GetInitialData()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDColorFormula> item in TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance())
		{
			if (item.Value.initial == 1)
			{
				list.Add(item.Value.id);
			}
		}
		return list;
	}

	protected override TDColorFormula OnGenData(TDColorFormula data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "Id", 0 },
			{ "sex", 1 },
			{ "part", 2 },
			{ "icon", 3 },
			{ "color1", 4 },
			{ "color2", 5 },
			{ "color3", 6 },
			{ "color4", 7 },
			{ "color5", 8 },
			{ "wardrobeId", 9 },
			{ "materialCfg", 10 },
			{ "commonRecommend", 11 },
			{ "initial", 12 }
		};
	}
}
