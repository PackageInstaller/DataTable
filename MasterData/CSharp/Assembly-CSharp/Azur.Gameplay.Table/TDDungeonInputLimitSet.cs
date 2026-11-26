using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDDungeonInputLimitSet
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance().GetInt(rowOffset, 0);

	public int group => TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance().GetInt(rowOffset, 1);

	public string inputActions => TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString inputActionsVStr => TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance().GetVString(rowOffset, 2);

	public string noticeWord => TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString noticeWordVStr => TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDDungeonInputLimitSet left, TDDungeonInputLimitSet right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonInputLimitSet left, TDDungeonInputLimitSet right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonInputLimitSet? left, TDDungeonInputLimitSet? right)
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

	public static bool operator !=(TDDungeonInputLimitSet? left, TDDungeonInputLimitSet? right)
	{
		return !(left == right);
	}
}
