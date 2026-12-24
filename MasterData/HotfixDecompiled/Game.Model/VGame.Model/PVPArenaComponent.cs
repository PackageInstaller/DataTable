namespace VGame.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.FairPVP)]
	public class PVPArenaComponent : Entity, IAwake, IReset
	{
		public EPVPArenaPhase CurrentPhase;

		public EPVPArenaPhase PreviousPhase;

		public bool HasGiveUp;

		public int CurWinCount;

		public List<int> PlayerTeamCharacterIds;

		public List<int> OpponentTeamCharacterIds;

		public EPVPGameMode GameMode { get; set; }

		public long CurrentPhaseEntityId { get; set; }

		public ZoneArenaMainInfo ArenaMainInfo { get; set; }

		public bool EnterNoReward { get; set; }

		public TeamSaveData TeamSaveData { get; set; }

		public VGame.Battle.Model.TeamExtraBuildData TeamExtraBuildData { get; set; }

		public BattleBuildConf BattleBuildConf { get; set; }

		public int MyTeamId { get; set; }

		public ulong OpponentGid { get; set; }

		public int IsOpponentRobot { get; set; }

		public RoomSvrRoleInfo MatchOpponentRole { get; set; }

		public bool EnableFrameSync { get; set; }

		public bool GameBeginReceived => ((PVPArenaComponent)(this)).GameBeginFight != null;

		public PvpGameFightInfo GameBeginFight { get; set; }

		public bool CurBattleIsWin { get; set; }

		public PVPBattleReportCache BattleReport { get; set; }

		public string ZoneName { get; set; }

		public string TeamIcon { get; set; }

		public string TeamName { get; set; }
	}
}
