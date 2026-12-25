using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReverseMoralePointPositiveAndNegativeImm : ActorBufReverseMoralePointPositiveAndNegativeBase
{
	public ActorBufReverseMoralePointPositiveAndNegativeImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}
}
