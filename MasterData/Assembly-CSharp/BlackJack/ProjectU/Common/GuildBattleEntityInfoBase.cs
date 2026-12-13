namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityInfoBase
{
	private int _0024jiA = 1;

	public int Version => _0024jiA;

	public void _0024NIb(int _1)
	{
		_0024jiA = _1;
	}

	public void _0024oIb()
	{
		_0024jiA++;
		_0024jiA = ((_0024jiA == int.MaxValue) ? 1 : _0024jiA);
	}

	public bool _0024OIb(int _1)
	{
		if (_1 == 0 || _0024jiA != _1)
		{
			return true;
		}
		return false;
	}
}
