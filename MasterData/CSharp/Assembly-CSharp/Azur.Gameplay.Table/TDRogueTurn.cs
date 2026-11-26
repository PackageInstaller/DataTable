using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDRogueTurn
{
	public int rowOffset;

	public int turnId => TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>.GetInstance().GetInt(rowOffset, 0);

	public string begintime => TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString begintimeVStr => TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>.GetInstance().GetVString(rowOffset, 1);

	public string endtime => TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString endtimeVStr => TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>.GetInstance().GetVString(rowOffset, 2);

	public int rewardGroupId => TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>.GetInstance().GetInt(rowOffset, 3);

	public int weeklyPoint => TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDRogueTurn left, TDRogueTurn right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueTurn left, TDRogueTurn right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueTurn? left, TDRogueTurn? right)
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

	public static bool operator !=(TDRogueTurn? left, TDRogueTurn? right)
	{
		return !(left == right);
	}
}
