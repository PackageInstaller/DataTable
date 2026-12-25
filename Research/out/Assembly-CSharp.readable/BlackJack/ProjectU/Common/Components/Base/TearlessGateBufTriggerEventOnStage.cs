namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		m_env._0024Upe(_0024Nnc(), _0024jNc());
	}

	private int _0024jNc()
	{
		return Config.P1;
	}
}
