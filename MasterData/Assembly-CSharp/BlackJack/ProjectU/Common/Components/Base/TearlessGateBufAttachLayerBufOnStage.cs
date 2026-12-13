namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufAttachLayerBufOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufAttachLayerBufOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024cpe()
	{
		m_env._0024voe(_0024zmc());
	}

	private int _0024zmc()
	{
		return Config.P1;
	}
}
