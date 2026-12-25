namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropOnKillAllMonster : TearlessGateBufTriggerable
{
	public TearlessGateBufDropOnKillAllMonster(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024tqe()
	{
		if (!base._0024tqe())
		{
			return false;
		}
		return m_env._0024tpe();
	}

	protected override void _0024rqe()
	{
		m_env._0024Spe(Config.ID, Config.P1);
	}
}
