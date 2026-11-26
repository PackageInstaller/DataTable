using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDColorFormula
{
	public int rowOffset;

	public int id => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetInt(rowOffset, 0);

	public int sex => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetInt(rowOffset, 1);

	public int part => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 3));

	public string color1 => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString color1VStr => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 4);

	public string color2 => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString color2VStr => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 5);

	public string color3 => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString color3VStr => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 6);

	public string color4 => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString color4VStr => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 7);

	public string color5 => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString color5VStr => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 8);

	public int wardrobeId => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetInt(rowOffset, 9);

	public string materialCfg => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString materialCfgVStr => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetVString(rowOffset, 10);

	public int commonRecommend => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetInt(rowOffset, 11);

	public int initial => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> GetColorIds()
	{
		List<int> list = new List<int>(4);
		if (color1 != "")
		{
			AddColorId(list, color1);
		}
		if (color2 != "")
		{
			AddColorId(list, color2);
		}
		if (color3 != "")
		{
			AddColorId(list, color3);
		}
		if (color4 != "")
		{
			AddColorId(list, color4);
		}
		if (color5 != "")
		{
			AddColorId(list, color5);
		}
		return list;
	}

	public List<int> GetEyeColorIds()
	{
		string[] array = new string[4] { color1, color2, color3, color4 };
		List<int> list = new List<int>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			if (string.IsNullOrEmpty(array[i]))
			{
				list.Add(-1);
			}
			else
			{
				list.Add(AvatarManager.ColorStringToInt(array[i]));
			}
		}
		return list;
	}

	private static void AddColorId(List<int> dst, string color)
	{
		if (!string.IsNullOrEmpty(color))
		{
			dst.Add(AvatarManager.ColorStringToInt(color));
		}
	}

	public static bool operator ==(TDColorFormula left, TDColorFormula right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDColorFormula left, TDColorFormula right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDColorFormula? left, TDColorFormula? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDColorFormula? left, TDColorFormula? right)
	{
		return !(left == right);
	}
}
