namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityInfoBase
{
	private int _0024bIA = 1;

	public int Version => _0024bIA;

	public void _0024Tjb(int p1)
	{
		_0024bIA = p1;
	}

	public void _0024ujb()
	{
		_0024bIA++;
		_0024bIA = ((_0024bIA == int.MaxValue) ? 1 : _0024bIA);
	}

	public bool _0024Ujb(int p1)
	{
		if (p1 == 0 || _0024bIA != p1)
		{
			return true;
		}
		return false;
	}
}
