using BlackJack.ProjectU.Common;

namespace behaviac;

public class CompareValue_BlackJack_ProjectU_Common_BattleGrid : ICompareValue<BattleGrid>
{
	public override bool _0024YYc(BattleGrid p1, BattleGrid p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(BattleGrid p1, BattleGrid p2)
	{
		return !_0024YYc(p1, p2);
	}
}
