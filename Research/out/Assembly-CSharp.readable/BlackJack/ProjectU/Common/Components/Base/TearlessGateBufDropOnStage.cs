namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufDropOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		m_env._0024Spe(Config.ID, Config.P1);
	}
}
