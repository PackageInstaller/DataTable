namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufAttachBufToMonsterOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufAttachBufToMonsterOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		m_env._0024sPe(m_env._0024rpe())?._0024SNc(_0024Mnc());
	}

	private int _0024Mnc()
	{
		return Config.P1;
	}
}
