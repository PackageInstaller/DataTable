using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDProductsMaterialGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int materialGroupId => TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public string material => TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString materialVStr => TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDProductsMaterialGroup left, TDProductsMaterialGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDProductsMaterialGroup left, TDProductsMaterialGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDProductsMaterialGroup? left, TDProductsMaterialGroup? right)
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

	public static bool operator !=(TDProductsMaterialGroup? left, TDProductsMaterialGroup? right)
	{
		return !(left == right);
	}
}
