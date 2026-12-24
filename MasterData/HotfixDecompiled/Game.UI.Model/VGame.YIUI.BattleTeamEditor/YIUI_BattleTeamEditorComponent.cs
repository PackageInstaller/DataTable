namespace VGame.YIUI.BattleTeamEditor
{
	public class YIUI_BattleTeamEditorComponent : Entity, IAwake, IDestroy
	{
		public bool IsInBattle;

		public BattleBuildConf MyBattleConf;

		public BattleBuildConf EnemyBattleConf;

		public float countDownTime;

		public int CurRound;

		public EBattleIntelType EnemyUnlockStatus;

		public int ExplosiveSfID;

		public int NextRound;

		public BoardData MyBoardData;

		public TeamSaveData MyTeamSaveData;

		public TeamExtraBuildData MyExtraData;

		public List<FP> MyOpenManaList = new List<FP>(3);

		public bool IsOpeningPanel;
	}
}
