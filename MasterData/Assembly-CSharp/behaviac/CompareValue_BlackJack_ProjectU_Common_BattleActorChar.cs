using BlackJack.ProjectU.Common;

namespace behaviac;

public class CompareValue_BlackJack_ProjectU_Common_BattleActorChar : ICompareValue<BattleActorChar>
{
	public override bool _0024HTc(BattleActorChar _1, BattleActorChar _1)
	{
		return _1 == _1;
	}

	public override bool _0024iTc(BattleActorChar _1, BattleActorChar _1)
	{
		return !_0024HTc(_1, _1);
	}
}
