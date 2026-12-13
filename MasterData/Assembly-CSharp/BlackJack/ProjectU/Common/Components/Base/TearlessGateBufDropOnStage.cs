namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufDropOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024qIe()
	{
		m_env._0024RHe(Config.ID, Config.P1);
	}
}
