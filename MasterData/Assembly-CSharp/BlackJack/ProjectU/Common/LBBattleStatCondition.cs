using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LBBattleStatCondition
{
	private readonly ConfigDataBattleStatCondInfo _0024zz;

	private int _0024Zz;

	public LBBattleStatCondition(int _1)
	{
		_0024zz = ConfigDataLoader.Instance.GetConfigDataBattleStatCondInfo(_1);
	}

	public ConfigDataBattleStatCondInfo _0024qEb()
	{
		return _0024zz;
	}

	public int _0024QEb()
	{
		return _0024qEb().ID;
	}

	public BattleStatCondType _0024rEb()
	{
		return _0024qEb().ConditonType;
	}

	public void _0024REb()
	{
		_0024Zz++;
	}

	public bool _0024sEb()
	{
		return _0024qEb().CanRepeat;
	}

	public bool _0024SEb()
	{
		if (!_0024sEb())
		{
			return _0024Zz <= 0;
		}
		return true;
	}
}
