namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class BattleTeamEditorPageData
	{
		public bool IsInBattle;

		public bool showMyTeamDetail;

		public bool showEnemyTeamDetail;

		public int CurRound;

		public int NextRound;

		public float CountDownTime;

		public BattleBuildConf MyBattleConf;

		public BattleBuildConf EnemyBattleConf;

		public BattleTeamEditorTeamData MyTeam = new BattleTeamEditorTeamData();

		public BattleTeamEditorTeamData EnemyTeam = new BattleTeamEditorTeamData();

		public BattleTeamEditorStrategyData MyStrategy = new BattleTeamEditorStrategyData();

		public BattleTeamEditorStrategyData EnemyStrategy = new BattleTeamEditorStrategyData();

		public List<BattleTeamEditorTacticSlotData> TacticSlots = new List<BattleTeamEditorTacticSlotData>();

		public List<BattleTeamEditorTacticSlotData> EnemyTacticSlots = new List<BattleTeamEditorTacticSlotData>();

		public string HelpText;

		public int ExplosiveSfID;

		public int TacticalAdjustState;
	}
}
