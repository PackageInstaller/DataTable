using BlackJack.ProjectU.Common;

namespace behaviac;

public class CompareValue_BlackJack_ProjectU_Common_BattleActorChar : ICompareValue<BattleActorChar>
{
	public override bool _0024YYc(BattleActorChar p1, BattleActorChar p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(BattleActorChar p1, BattleActorChar p2)
	{
		return !_0024YYc(p1, p2);
	}
}
