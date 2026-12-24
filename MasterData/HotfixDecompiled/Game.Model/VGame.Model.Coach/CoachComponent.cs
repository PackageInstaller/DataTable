namespace VGame.Model.Coach
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.Coach)]
	public class CoachComponent : Entity, IAwake, IReset
	{
		public const string Module = "Coach";

		public const string CoachLastFightResult = "CoachLastFightResult";

		public const string CoachChallengeLevel = "CoachChallengeLevel";

		public const string CoachMaxLevel = "CoachMaxLevel";

		public int CoachLevel;

		public List<ActivatePrivilegeInfo> ActivePrivileges;

		public int TodaySupplyTimes;

		public long LastSupplyts;

		public int SupplyDeliverTime;

		public const string CoachLastShowRedPrivilegeCount = "CoachLastShowRedPrivilegeCount";
	}
}
