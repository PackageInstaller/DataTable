namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerDamage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerDamage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024cpe()
	{
		if (m_env._0024Eoe().Next(10000) < Config.P2)
		{
			m_env._0024Xoe(Config.P1, m_env._0024coe());
		}
	}
}
