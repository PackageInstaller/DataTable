using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufReverseMoralePointBase : ActorBufTriggerable
{
	protected ActorBufReverseMoralePointBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		IBattleActorEnv battleActorEnv = _0024El();
		int num = battleActorEnv._0024CFd();
		int num2 = battleActorEnv._0024cFd();
		int num3 = num - num2;
		battleActorEnv._0024DFd(num3 - num2);
	}
}
