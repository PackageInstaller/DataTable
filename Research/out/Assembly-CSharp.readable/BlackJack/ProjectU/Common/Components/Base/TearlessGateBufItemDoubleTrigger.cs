namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufItemDoubleTrigger : TearlessGateBufBase
{
	public TearlessGateBufItemDoubleTrigger(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024tqe()
	{
		if (!base._0024tqe())
		{
			return false;
		}
		return m_env._0024Tpe().Next(10000) < Config.P1;
	}
}
