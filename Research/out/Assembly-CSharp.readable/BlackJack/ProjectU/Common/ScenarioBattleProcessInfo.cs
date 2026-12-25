namespace BlackJack.ProjectU.Common;

public class ScenarioBattleProcessInfo
{
	private BattleProcessInfo _0024PV;

	public ScenarioBattleProcessInfo(BattleProcessInfo p1)
	{
		_0024PV = p1;
	}

	public int _0024jzA()
	{
		return _0024PV.m_params[0];
	}

	public void _0024JzA(int p1)
	{
		_0024PV.m_params[0] = p1;
	}
}
