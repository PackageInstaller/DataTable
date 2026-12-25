namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventByUseFaBaoCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventByUseFaBaoCountOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024tqe()
	{
		if (!base._0024tqe())
		{
			return false;
		}
		int num = _0024INc();
		if (num == 0)
		{
			return false;
		}
		return num % _0024HNc() == 0;
	}

	protected override void _0024rqe()
	{
		m_env._0024Upe(_0024Nnc(), _0024iNc());
	}

	private int _0024HNc()
	{
		return Config.P1;
	}

	private int _0024iNc()
	{
		return Config.P2;
	}

	private int _0024INc()
	{
		return m_env._0024Vpe(TearlessGateStatType.UseFaBao);
	}
}
