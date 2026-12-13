namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufAttachBufToMonsterOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufAttachBufToMonsterOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024cpe()
	{
		m_env._0024dOe(m_env._0024coe())?._0024Enc(_0024Ymc());
	}

	private int _0024Ymc()
	{
		return Config.P1;
	}
}
