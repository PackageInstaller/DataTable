namespace VGame.Battle.Model
{
	public struct BattleWorldTeam
	{
		public int TeamId;

		public ETeamState State;

		public FP Hp;

		public FP HpMax;

		public FP Pp;

		public FP PpMax;

		public int MemberStart;

		public int MemberCount;

		public bool InInit;

		public FP Guard;

		public FP GuardMax;

		public FP Ap;

		public FP ApMax;

		public bool CanGetAttackChance;

		public FP PauseTime;

		public FP PauseTimeMax;

		public FP RoundScore;

		public FP AgainstNum;

		public int TacticStart;

		public int TacticCount;

		public int BuffStart;

		public int BuffCount;

		public int FeatureSkillStart;

		public int FeatureSkillCount;

		public int NumericStart;

		public int TokenStateStart;

		public int TokenStateCount;

		public int BoardId;

		public int TotalCost;

		public int TacticFeatureStart;

		public int BlockFeatureCount;

		public int DodgeFeatureCount;

		public int FocusFeatureCount;

		public int CrushFeatureCount;

		public int AgainstWinStart;

		public int AgainstWinCount;

		public int ViewForceIdx;

		public bool Human;

		public bool InForceChange;

		public int BackUpTacticStart;

		public int BackUpTacticCount;

		public int BackupConfStart;

		public int BackupConfCount;

		public int BoardSize;

		public int TotalStar;

		public BattleTeamBuild Build;
	}
}
