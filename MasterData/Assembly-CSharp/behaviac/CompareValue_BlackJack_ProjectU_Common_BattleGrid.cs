using BlackJack.ProjectU.Common;

namespace behaviac;

public class CompareValue_BlackJack_ProjectU_Common_BattleGrid : ICompareValue<BattleGrid>
{
	public override bool _0024HTc(BattleGrid _1, BattleGrid _1)
	{
		return _1 == _1;
	}

	public override bool _0024iTc(BattleGrid _1, BattleGrid _1)
	{
		return !_0024HTc(_1, _1);
	}
}
