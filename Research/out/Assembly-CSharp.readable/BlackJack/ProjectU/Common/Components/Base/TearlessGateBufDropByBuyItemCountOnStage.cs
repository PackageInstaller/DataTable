namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropByBuyItemCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufDropByBuyItemCountOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024tqe()
	{
		if (!base._0024tqe())
		{
			return false;
		}
		int num = m_env._0024Vpe(TearlessGateStatType.BuyActiveItem);
		if (num == 0)
		{
			return false;
		}
		return num % Config.P2 == 0;
	}

	protected override void _0024rqe()
	{
		m_env._0024Spe(Config.ID, Config.P1);
	}
}
