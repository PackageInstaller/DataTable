namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventByUseFaBaoCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventByUseFaBaoCountOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024sIe()
	{
		if (!base._0024sIe())
		{
			return false;
		}
		int num = _0024vkc();
		if (num == 0)
		{
			return false;
		}
		return num % _0024ukc() == 0;
	}

	protected override void _0024qIe()
	{
		m_env._0024THe(_0024akc(), _0024Ukc());
	}

	private int _0024ukc()
	{
		return Config.P1;
	}

	private int _0024Ukc()
	{
		return Config.P2;
	}

	private int _0024vkc()
	{
		return m_env._0024UHe(TearlessGateStatType.UseFaBao);
	}
}
