namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropByBuyItemCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufDropByBuyItemCountOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024sIe()
	{
		if (!base._0024sIe())
		{
			return false;
		}
		int num = m_env._0024UHe(TearlessGateStatType.BuyActiveItem);
		if (num == 0)
		{
			return false;
		}
		return num % Config.P2 == 0;
	}

	protected override void _0024qIe()
	{
		m_env._0024RHe(Config.ID, Config.P1);
	}
}
