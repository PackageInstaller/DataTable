using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDClothingFormula
{
	public int rowOffset;

	public int id => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetInt(rowOffset, 0);

	public string icon => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString iconVStr => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetVString(rowOffset, 1);

	public string color1 => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString color1VStr => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetVString(rowOffset, 2);

	public string color2 => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString color2VStr => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetVString(rowOffset, 3);

	public string color3 => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString color3VStr => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetVString(rowOffset, 4);

	public string color4 => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString color4VStr => TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>.GetInstance().GetVString(rowOffset, 5);

	public static bool operator ==(TDClothingFormula left, TDClothingFormula right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDClothingFormula left, TDClothingFormula right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDClothingFormula? left, TDClothingFormula? right)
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

	public static bool operator !=(TDClothingFormula? left, TDClothingFormula? right)
	{
		return !(left == right);
	}
}
