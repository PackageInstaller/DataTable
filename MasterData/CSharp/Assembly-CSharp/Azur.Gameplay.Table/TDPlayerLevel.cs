using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDPlayerLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int exp => TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int stamina => TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDPlayerLevel left, TDPlayerLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlayerLevel left, TDPlayerLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlayerLevel? left, TDPlayerLevel? right)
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

	public static bool operator !=(TDPlayerLevel? left, TDPlayerLevel? right)
	{
		return !(left == right);
	}
}
