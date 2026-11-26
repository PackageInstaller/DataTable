using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDReddot
{
	public int rowOffset;

	public int id => TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().GetInt(rowOffset, 0);

	public string name => TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString nameVStr => TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().GetVString(rowOffset, 1);

	public int parentId => TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().GetInt(rowOffset, 2);

	public string path => TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString pathVStr => TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().GetVString(rowOffset, 3);

	public int type => TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().GetInt(rowOffset, 4);

	public int position => TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDReddot left, TDReddot right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDReddot left, TDReddot right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDReddot? left, TDReddot? right)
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

	public static bool operator !=(TDReddot? left, TDReddot? right)
	{
		return !(left == right);
	}
}
