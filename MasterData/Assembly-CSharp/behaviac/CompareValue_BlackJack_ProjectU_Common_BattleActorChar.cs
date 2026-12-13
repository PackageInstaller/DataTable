using BlackJack.ProjectU.Common;

namespace behaviac;

public class CompareValue_BlackJack_ProjectU_Common_BattleActorChar : ICompareValue<BattleActorChar>
{
	public override bool _0024Dyc(BattleActorChar _1, BattleActorChar _1)
	{
		return _1 == _1;
	}

	public override bool _0024eyc(BattleActorChar _1, BattleActorChar _1)
	{
		return !_0024Dyc(_1, _1);
	}
}
