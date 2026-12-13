namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropOnKillAllMonster : TearlessGateBufTriggerable
{
	public TearlessGateBufDropOnKillAllMonster(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024sIe()
	{
		if (!base._0024sIe())
		{
			return false;
		}
		return m_env._0024sHe();
	}

	protected override void _0024qIe()
	{
		m_env._0024RHe(Config.ID, Config.P1);
	}
}
