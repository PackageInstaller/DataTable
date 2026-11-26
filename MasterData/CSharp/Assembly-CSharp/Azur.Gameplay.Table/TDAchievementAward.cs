using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDAchievementAward
{
	public int rowOffset;

	public int id => TDBaseTable<TDAchievementAwardTable, TDAchievementAward, int>.GetInstance().GetInt(rowOffset, 0);

	public int achiPoint => TDBaseTable<TDAchievementAwardTable, TDAchievementAward, int>.GetInstance().GetInt(rowOffset, 1);

	public string reward => TDBaseTable<TDAchievementAwardTable, TDAchievementAward, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString rewardVStr => TDBaseTable<TDAchievementAwardTable, TDAchievementAward, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDAchievementAward left, TDAchievementAward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAchievementAward left, TDAchievementAward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAchievementAward? left, TDAchievementAward? right)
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

	public static bool operator !=(TDAchievementAward? left, TDAchievementAward? right)
	{
		return !(left == right);
	}
}
