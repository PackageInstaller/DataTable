namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerDamage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerDamage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		if (m_env._0024Tpe().Next(10000) < Config.P2)
		{
			m_env._0024MPe(Config.P1, m_env._0024rpe());
		}
	}
}
