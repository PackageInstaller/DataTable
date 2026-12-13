using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufReverseMoralePointPositiveAndNegativeBase : ActorBufTriggerable
{
	protected ActorBufReverseMoralePointPositiveAndNegativeBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		IBattleActorEnv battleActorEnv = _0024El();
		int num = battleActorEnv._0024yZC();
		battleActorEnv._0024aad(-num);
	}
}
