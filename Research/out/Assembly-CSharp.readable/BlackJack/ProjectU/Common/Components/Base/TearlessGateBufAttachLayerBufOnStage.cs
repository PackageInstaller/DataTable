namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufAttachLayerBufOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufAttachLayerBufOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		m_env._0024kPe(_0024nnc());
	}

	private int _0024nnc()
	{
		return Config.P1;
	}
}
