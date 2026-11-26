using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDBattlePassReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int teamId => TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int level => TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance().GetInt(rowOffset, 2);

	public string commonReward => TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString commonRewardVStr => TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance().GetVString(rowOffset, 3);

	public string advancedReward => TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString advancedRewardVStr => TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance().GetVString(rowOffset, 4);

	public int soulessenceMark => TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance().GetInt(rowOffset, 5);

	public int special => TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDBattlePassReward left, TDBattlePassReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattlePassReward left, TDBattlePassReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattlePassReward? left, TDBattlePassReward? right)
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

	public static bool operator !=(TDBattlePassReward? left, TDBattlePassReward? right)
	{
		return !(left == right);
	}
}
