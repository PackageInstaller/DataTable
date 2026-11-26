using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelCompetitionRank
{
	public int rowOffset;

	public int iD => TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_competition_rank", TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetVString(rowOffset, 1));

	public int levlUpExp => TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetInt(rowOffset, 2);

	public int vModulus => TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetInt(rowOffset, 3);

	public int fModulus => TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetInt(rowOffset, 4);

	public int fluxNum => TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetInt(rowOffset, 5);

	public int rankReset => TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetInt(rowOffset, 6);

	public LangString rankTip => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_competition_rank", TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] rankTipIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] numIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().GetVString(rowOffset, 10));

	public static bool operator ==(TDKiboDuelCompetitionRank left, TDKiboDuelCompetitionRank right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelCompetitionRank left, TDKiboDuelCompetitionRank right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelCompetitionRank? left, TDKiboDuelCompetitionRank? right)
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

	public static bool operator !=(TDKiboDuelCompetitionRank? left, TDKiboDuelCompetitionRank? right)
	{
		return !(left == right);
	}
}
