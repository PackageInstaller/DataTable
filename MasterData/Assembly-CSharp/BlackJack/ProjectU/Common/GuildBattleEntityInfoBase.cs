namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityInfoBase
{
	private int _0024giA = 1;

	public int Version => _0024giA;

	public void _0024lIb(int _1)
	{
		_0024giA = _1;
	}

	public void _0024LIb()
	{
		_0024giA++;
		_0024giA = ((_0024giA == int.MaxValue) ? 1 : _0024giA);
	}

	public bool _0024mIb(int _1)
	{
		if (_1 == 0 || _0024giA != _1)
		{
			return true;
		}
		return false;
	}
}
