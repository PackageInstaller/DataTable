namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufItemDoubleTrigger : TearlessGateBufBase
{
	public TearlessGateBufItemDoubleTrigger(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024epe()
	{
		if (!base._0024epe())
		{
			return false;
		}
		return m_env._0024Eoe().Next(10000) < Config.P1;
	}
}
