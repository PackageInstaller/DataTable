namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropOrTriggerEventByFishCoinCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufDropOrTriggerEventByFishCoinCountOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		int num = m_env._0024RPe() / Config.P1;
		if (_0024qnc() != 0)
		{
			m_env._0024Spe(Config.ID, _0024qnc(), num);
		}
		if (_0024Qnc() != 0)
		{
			while (num > 0)
			{
				m_env._0024Upe(_0024Nnc(), _0024Qnc());
				num--;
			}
		}
	}

	private int _0024qnc()
	{
		return Config.P2;
	}

	private int _0024Qnc()
	{
		return Config.P3;
	}
}
