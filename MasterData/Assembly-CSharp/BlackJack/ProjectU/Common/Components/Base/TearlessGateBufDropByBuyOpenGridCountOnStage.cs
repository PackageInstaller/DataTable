namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropByBuyOpenGridCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufDropByBuyOpenGridCountOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024qIe()
	{
		int num = m_env._0024nHe() / Config.P1;
		m_env._0024RHe(Config.ID, Config.P2, num);
	}
}
