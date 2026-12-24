namespace VGame.Model
{
	[ComponentOf(typeof(PVPArenaComponent))]
	public class PVPPeakComponent : Entity, IAwake, IDestroy
	{
		public List<PvpHistoryBriefInfo> PvpHistoryBriefList;

		public int PvpHistoryOffset;

		public int PvpHistoryTotalCnt;

		public PvpHistoryDetailInfo CurPvpHistoryDetail;

		public ETTask<bool> DetailReqTask;

		public long DetailReqId;

		public int RankScore { get; set; }

		public int RankTier { get; set; }

		public int SeasonId { get; set; }

		public List<int> SelectedTeamCharacterIds { get; set; }
	}
}
