namespace VGame.Model.Coach
{
	[ComponentOf(typeof(CoachComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class CoachRunningComponent : Entity, IAwake
	{
		public int MaxPrivilegeCount;

		public int MaxPrivilegePoints;

		public int RankPercent;

		public int NotRanking;

		public KeyedList<CoachPrivilegeData, int> Privileges;

		public bool IsSupplySend;

		public int NewSeasonFlag;

		public int TodaySupplyCount;

		public long LastSupplyTimestamp;

		public List<GloryMemoryTeamBriefData> TeamBriefList;

		public Dictionary<int, GloryMemoryTeamDetailData> TeamDetailDict;

		public const string CoachSelectTeamId = "CoachSelectTeamId";

		public const string CoachSelectSlotId = "CoachSelectSLotId";
	}
}
