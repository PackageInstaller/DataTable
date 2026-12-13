namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventByBuyOpenGridCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventByBuyOpenGridCountOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024qIe()
	{
		for (int num = m_env._0024nHe() / Config.P1; num > 0; num--)
		{
			m_env._0024THe(_0024akc(), Config.P2);
		}
	}
}
