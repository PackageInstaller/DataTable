namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventByBuyOpenGridCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventByBuyOpenGridCountOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		for (int num = m_env._0024ope() / Config.P1; num > 0; num--)
		{
			m_env._0024Upe(_0024Nnc(), Config.P2);
		}
	}
}
