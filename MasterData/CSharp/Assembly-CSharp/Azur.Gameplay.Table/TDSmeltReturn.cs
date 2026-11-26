using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDSmeltReturn
{
	public int rowOffset;

	public int id => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetInt(rowOffset, 1);

	public int itemId => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetInt(rowOffset, 2);

	public string homeCoinNumber => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString homeCoinNumberVStr => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetVString(rowOffset, 3);

	public string homeCoindumpNumber => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString homeCoindumpNumberVStr => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetVString(rowOffset, 4);

	public string smeltCoinNumber => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString smeltCoinNumberVStr => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetVString(rowOffset, 5);

	public string dustNumber => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString dustNumberVStr => TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>.GetInstance().GetVString(rowOffset, 6);

	public static bool operator ==(TDSmeltReturn left, TDSmeltReturn right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSmeltReturn left, TDSmeltReturn right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSmeltReturn? left, TDSmeltReturn? right)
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

	public static bool operator !=(TDSmeltReturn? left, TDSmeltReturn? right)
	{
		return !(left == right);
	}
}
