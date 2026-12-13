namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventByUseFaBaoCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventByUseFaBaoCountOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024epe()
	{
		if (!base._0024epe())
		{
			return false;
		}
		int num = _0024UMc();
		if (num == 0)
		{
			return false;
		}
		return num % _0024TMc() == 0;
	}

	protected override void _0024cpe()
	{
		m_env._0024Foe(_0024Zmc(), _0024uMc());
	}

	private int _0024TMc()
	{
		return Config.P1;
	}

	private int _0024uMc()
	{
		return Config.P2;
	}

	private int _0024UMc()
	{
		return m_env._0024Goe(TearlessGateStatType.UseFaBao);
	}
}
