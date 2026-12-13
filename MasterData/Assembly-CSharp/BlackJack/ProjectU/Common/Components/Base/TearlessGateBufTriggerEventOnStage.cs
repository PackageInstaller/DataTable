namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024qIe()
	{
		m_env._0024THe(_0024akc(), _0024Vkc());
	}

	private int _0024Vkc()
	{
		return Config.P1;
	}
}
