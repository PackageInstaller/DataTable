namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropOnUsedActiveItem : TearlessGateBufTriggerable
{
	public TearlessGateBufDropOnUsedActiveItem(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024epe()
	{
		if (!base._0024epe())
		{
			return false;
		}
		int num = m_env._0024Goe(TearlessGateStatType.UseAciveItem);
		if (num == 0)
		{
			return false;
		}
		return num % Config.P2 == 0;
	}

	protected override void _0024cpe()
	{
		m_env._0024Doe(Config.ID, Config.P1);
	}
}
