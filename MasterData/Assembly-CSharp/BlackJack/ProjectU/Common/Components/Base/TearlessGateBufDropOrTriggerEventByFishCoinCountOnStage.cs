namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropOrTriggerEventByFishCoinCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufDropOrTriggerEventByFishCoinCountOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024qIe()
	{
		int num = m_env._0024Qie() / Config.P1;
		if (_0024Ckc() != 0)
		{
			m_env._0024RHe(Config.ID, _0024Ckc(), num);
		}
		if (_0024dkc() != 0)
		{
			while (num > 0)
			{
				m_env._0024THe(_0024akc(), _0024dkc());
				num--;
			}
		}
	}

	private int _0024Ckc()
	{
		return Config.P2;
	}

	private int _0024dkc()
	{
		return Config.P3;
	}
}
