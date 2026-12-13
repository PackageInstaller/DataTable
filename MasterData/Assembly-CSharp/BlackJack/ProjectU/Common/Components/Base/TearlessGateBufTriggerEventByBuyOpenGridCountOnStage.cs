namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventByBuyOpenGridCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventByBuyOpenGridCountOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024cpe()
	{
		for (int num = m_env._0024zNe() / Config.P1; num > 0; num--)
		{
			m_env._0024Foe(_0024Zmc(), Config.P2);
		}
	}
}
