using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDTalentRankReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDTalentRankRewardTable, TDTalentRankReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int level => TDBaseTable<TDTalentRankRewardTable, TDTalentRankReward, int>.GetInstance().GetInt(rowOffset, 1);

	public string item => TDBaseTable<TDTalentRankRewardTable, TDTalentRankReward, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString itemVStr => TDBaseTable<TDTalentRankRewardTable, TDTalentRankReward, int>.GetInstance().GetVString(rowOffset, 2);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTalentRankRewardTable, TDTalentRankReward, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDTalentRankReward left, TDTalentRankReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTalentRankReward left, TDTalentRankReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTalentRankReward? left, TDTalentRankReward? right)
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

	public static bool operator !=(TDTalentRankReward? left, TDTalentRankReward? right)
	{
		return !(left == right);
	}
}
