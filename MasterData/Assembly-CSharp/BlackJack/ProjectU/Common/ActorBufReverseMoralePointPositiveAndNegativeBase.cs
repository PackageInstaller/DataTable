using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufReverseMoralePointPositiveAndNegativeBase : ActorBufTriggerable
{
	protected ActorBufReverseMoralePointPositiveAndNegativeBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		IBattleActorEnv battleActorEnv = _0024El();
		int num = battleActorEnv._0024cFd();
		battleActorEnv._0024eFd(-num);
	}
}
