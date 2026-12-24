namespace VGame.Battle.Model
{
	[CultivationDataObservable(null)]
	[ComponentOf(typeof(Scene))]
	[OutsideBattleWorld]
	public class DungeonComponent : Entity, IAwake, IDestroy
	{
		public const string Module = "Battle";

		public const int CultivationNightMatchRegionID = 320007;

		public const int CultivationNightMatchNameID = 320008;

		public int DungeonID;

		public cfg.DungeonConf.EDungeonType DungeonType;

		public int DungeonLevelID;

		public uint DungeonBattleID;

		public int DungeonBattleSeed;

		public DungeonTeamData PlayerTeamData;

		public DungeonTeamData EnemyTeamData;

		public readonly Dictionary<int, DungeonExplosionData> ExplosionDict = new Dictionary<int, DungeonExplosionData>();

		public ISystemAdditionalDungeonData AdditionalData;

		public BattleResumeData ResumeData;

		public bool IsBacktracking;

		public readonly List<BattleReport> BattleReports = new List<BattleReport>();

		public PVEDebugInfo debugInfo = new PVEDebugInfo();
	}
}
