namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster : TearlessGateBufBase
{
	public TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public void _0024Ync(Grid2D p1)
	{
		m_env._0024oPe(_0024znc(), _0024znc(), p1, _0024Nnc());
		_0024Onc();
	}

	private int _0024znc()
	{
		return Config.P1;
	}
}
