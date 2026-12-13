namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropOrTriggerEventByFishCoinCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufDropOrTriggerEventByFishCoinCountOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024cpe()
	{
		int num = m_env._0024COe() / Config.P1;
		if (_0024cMc() != 0)
		{
			m_env._0024Doe(Config.ID, _0024cMc(), num);
		}
		if (_0024CMc() != 0)
		{
			while (num > 0)
			{
				m_env._0024Foe(_0024Zmc(), _0024CMc());
				num--;
			}
		}
	}

	private int _0024cMc()
	{
		return Config.P2;
	}

	private int _0024CMc()
	{
		return Config.P3;
	}
}
