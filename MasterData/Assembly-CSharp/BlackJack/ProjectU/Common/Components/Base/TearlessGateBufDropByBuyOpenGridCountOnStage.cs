namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropByBuyOpenGridCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufDropByBuyOpenGridCountOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		int p = m_env._0024ope() / Config.P1;
		m_env._0024Spe(Config.ID, Config.P2, p);
	}
}
