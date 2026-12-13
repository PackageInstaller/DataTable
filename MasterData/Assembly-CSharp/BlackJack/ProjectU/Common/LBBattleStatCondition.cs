using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LBBattleStatCondition
{
	private readonly ConfigDataBattleStatCondInfo _0024wz;

	private int _0024Wz;

	public LBBattleStatCondition(int _1)
	{
		_0024wz = ConfigDataLoader.Instance.GetConfigDataBattleStatCondInfo(_1);
	}

	public ConfigDataBattleStatCondInfo _0024OEb()
	{
		return _0024wz;
	}

	public int _0024pEb()
	{
		return _0024OEb().ID;
	}

	public BattleStatCondType _0024PEb()
	{
		return _0024OEb().ConditonType;
	}

	public void _0024qEb()
	{
		_0024Wz++;
	}

	public bool _0024QEb()
	{
		return _0024OEb().CanRepeat;
	}

	public bool _0024rEb()
	{
		if (!_0024QEb())
		{
			return _0024Wz <= 0;
		}
		return true;
	}
}
