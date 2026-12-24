namespace VGame.ModelView
{
	public struct BattleLineupCommand
	{
		public EBattleLineupCommand Kind;

		public int TeamId;

		public TeamSaveData Data;

		public EBattleTeamApply Flags;

		public bool IgnoreEffect;
	}
}
