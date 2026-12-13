namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster : TearlessGateBufBase
{
	public TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public void _0024lkc(Grid2D _1)
	{
		m_env._0024nie(_0024Lkc(), _0024Lkc(), _1, _0024akc());
		_0024bkc();
	}

	private int _0024Lkc()
	{
		return Config.P1;
	}
}
