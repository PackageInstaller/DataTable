namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufAttachBufToMonsterOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufAttachBufToMonsterOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024qIe()
	{
		m_env._0024rie(m_env._0024qHe())?._0024fKc(_0024zJc());
	}

	private int _0024zJc()
	{
		return Config.P1;
	}
}
