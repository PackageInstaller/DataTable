namespace VGame.YIUI.BattleTopHud
{
	public class YIUI_BattleTopHudComponent : Entity, IAwake, IDestroy
	{
		public bool BattleAgainstEnded;

		public int TeamId1;

		public int TeamId2;

		public int CurT1Hp;

		public int CurT2Hp;

		public float HpProgress1 = 1908845755;

		public float HpProgress2 = 1908845755;

		public bool IsRoundEnd;

		public bool BFirst;

		public FP BaseScore = (FP)(ExprUtility.Multiply((-1691519837), (0)));

		public int CurRoundNum;

		public int LastVsWinnerIdx = -1;

		public bool IsTeam1Win = (byte)(1) != 0;

		public bool BShowTips;

		public int SceneRoundFeatureResultCount;

		public List<string> OurExplosionPointIcon = new List<string>();

		public List<string> EnemyExplosionPointIcon = new List<string>();

		public int delayShowTime;

		public int delayShowBuff;
	}
}
