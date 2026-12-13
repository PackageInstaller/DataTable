namespace BlackJack.ProjectU.Common;

public class ScenarioBattleProcessInfo
{
	private BattleProcessInfo _0024AV;

	public ScenarioBattleProcessInfo(BattleProcessInfo _1)
	{
		_0024AV = _1;
	}

	public int _0024nYA()
	{
		return _0024AV.m_params[0];
	}

	public void _0024NYA(int _1)
	{
		_0024AV.m_params[0] = _1;
	}
}
