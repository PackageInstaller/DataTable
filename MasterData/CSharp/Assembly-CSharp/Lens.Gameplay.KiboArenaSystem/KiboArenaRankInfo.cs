using System;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.KiboArenaSystem;

public class KiboArenaRankInfo
{
	public ulong points;

	public int rank;

	public int season;

	public int history_max_rank;

	public int streak;

	public uint[] rewarded_rank = new uint[0];

	public ulong total_point;

	public ulong pre_point;

	public ulong startTime;

	public ulong endTime;

	public bool isNewSeason;

	private int m_rankSeason;

	private int m_seasonInfoSeason;

	public bool isSeasonRankSynced
	{
		get
		{
			if (rank > 0)
			{
				return m_rankSeason == m_seasonInfoSeason;
			}
			return false;
		}
	}

	public void UpdateServerData(CommonMatchRank serverData)
	{
		points = (ulong)serverData.points;
		rank = (int)serverData.rank;
		season = (int)serverData.season;
		m_rankSeason = (int)serverData.season;
		history_max_rank = (int)serverData.historyMaxRank;
		streak = (int)serverData.streak;
		if (serverData.rewardedRanks != null)
		{
			rewarded_rank = serverData.rewardedRanks;
		}
		else
		{
			rewarded_rank = Array.Empty<uint>();
		}
		AzurWorld.RedDotMgr.MarkDirty("KiboArenaRankReward");
		AzurWorld.RedDotMgr.MarkDirty("KiboDuel_MapNodeDisplay");
		pre_point = total_point;
		total_point = (ulong)serverData.totalPoint;
	}

	public void UpdateSeasonData(SCKiboDuelArenaCompetitionSeasonSync seasonData)
	{
		season = (int)seasonData.season;
		m_seasonInfoSeason = (int)seasonData.season;
		startTime = (ulong)seasonData.startTime;
		endTime = (ulong)seasonData.endTime;
		isNewSeason = seasonData.isNewSeason;
		AzurWorld.RedDotMgr.MarkDirty("KiboArenaRankReward");
		AzurWorld.RedDotMgr.MarkDirty("KiboDuel_MapNodeDisplay");
		if (isNewSeason)
		{
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.KiboArenaRankActivityEnd);
		}
	}
}
