using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDMultiDungeonGroup
{
	public int rowOffset;

	public int dungeonGroupId => TDBaseTable<TDMultiDungeonGroupTable, TDMultiDungeonGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public string openTime => TDBaseTable<TDMultiDungeonGroupTable, TDMultiDungeonGroup, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString openTimeVStr => TDBaseTable<TDMultiDungeonGroupTable, TDMultiDungeonGroup, int>.GetInstance().GetVString(rowOffset, 1);

	public string closeTime => TDBaseTable<TDMultiDungeonGroupTable, TDMultiDungeonGroup, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString closeTimeVStr => TDBaseTable<TDMultiDungeonGroupTable, TDMultiDungeonGroup, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDMultiDungeonGroup left, TDMultiDungeonGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMultiDungeonGroup left, TDMultiDungeonGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMultiDungeonGroup? left, TDMultiDungeonGroup? right)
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

	public static bool operator !=(TDMultiDungeonGroup? left, TDMultiDungeonGroup? right)
	{
		return !(left == right);
	}
}
