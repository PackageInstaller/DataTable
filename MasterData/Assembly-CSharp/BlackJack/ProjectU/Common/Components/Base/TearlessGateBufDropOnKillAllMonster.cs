namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropOnKillAllMonster : TearlessGateBufTriggerable
{
	public TearlessGateBufDropOnKillAllMonster(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024epe()
	{
		if (!base._0024epe())
		{
			return false;
		}
		return m_env._0024eoe();
	}

	protected override void _0024cpe()
	{
		m_env._0024Doe(Config.ID, Config.P1);
	}
}
