namespace VGame.Battle.Model
{
	public sealed class BattleSettleTeam
	{
		public int TeamId;

		public bool Human;

		public FP Hp;

		public FP MaxHp;

		public int CellBoxStar;

		public TeamStatisticData Statistic;

		public readonly List<BattleSettleMember> Members = new List<BattleSettleMember>(4);
	}
}
