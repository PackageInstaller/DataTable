using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class LBBattleStatCondition
{
	private readonly ConfigDataBattleStatCondInfo _0024rZ;

	private int _0024RZ;

	public LBBattleStatCondition(int p1)
	{
		_0024rZ = ConfigDataLoader.Instance.GetConfigDataBattleStatCondInfo(p1);
	}

	public ConfigDataBattleStatCondInfo _0024wfb()
	{
		return _0024rZ;
	}

	public int _0024Wfb()
	{
		return _0024wfb().ID;
	}

	public BattleStatCondType _0024xfb()
	{
		return _0024wfb().ConditonType;
	}

	public void _0024Xfb()
	{
		_0024RZ++;
	}

	public bool _0024yfb()
	{
		return _0024wfb().CanRepeat;
	}

	public bool _0024Yfb()
	{
		if (!_0024yfb())
		{
			return _0024RZ <= 0;
		}
		return true;
	}
}
