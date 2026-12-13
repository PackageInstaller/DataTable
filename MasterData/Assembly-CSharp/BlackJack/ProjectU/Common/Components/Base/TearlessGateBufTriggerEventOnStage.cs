namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024cpe()
	{
		m_env._0024Foe(_0024Zmc(), _0024vMc());
	}

	private int _0024vMc()
	{
		return Config.P1;
	}
}
