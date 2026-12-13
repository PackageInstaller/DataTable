namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufAttachLayerBufOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufAttachLayerBufOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024qIe()
	{
		m_env._0024jie(_0024ZJc());
	}

	private int _0024ZJc()
	{
		return Config.P1;
	}
}
