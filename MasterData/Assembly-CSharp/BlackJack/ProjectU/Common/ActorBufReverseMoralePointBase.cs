using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufReverseMoralePointBase : ActorBufTriggerable
{
	protected ActorBufReverseMoralePointBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		IBattleActorEnv battleActorEnv = _0024El();
		int num = battleActorEnv._0024AEd();
		int num2 = battleActorEnv._0024aEd();
		int num3 = num - num2;
		battleActorEnv._0024BEd(num3 - num2);
	}
}
