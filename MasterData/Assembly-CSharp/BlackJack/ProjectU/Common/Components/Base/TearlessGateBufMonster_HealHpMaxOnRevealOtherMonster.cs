namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster : TearlessGateBufBase
{
	public TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public void _0024KMc(Grid2D _1)
	{
		m_env._0024zoe(_0024lMc(), _0024lMc(), _1, _0024Zmc());
		_0024AMc();
	}

	private int _0024lMc()
	{
		return Config.P1;
	}
}
