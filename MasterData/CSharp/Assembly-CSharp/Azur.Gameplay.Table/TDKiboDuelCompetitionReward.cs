using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelCompetitionReward
{
	public int rowOffset;

	public int iD => TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_competition_reward", TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] numIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance().GetVString(rowOffset, 2));

	public string condition => TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString conditionVStr => TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance().GetVString(rowOffset, 3);

	public string reward => TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rewardVStr => TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDKiboDuelCompetitionReward left, TDKiboDuelCompetitionReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelCompetitionReward left, TDKiboDuelCompetitionReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelCompetitionReward? left, TDKiboDuelCompetitionReward? right)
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

	public static bool operator !=(TDKiboDuelCompetitionReward? left, TDKiboDuelCompetitionReward? right)
	{
		return !(left == right);
	}
}
