namespace BlackJack.ProjectU.Common.Components.Base;

public class ShilipoGameDataContainerBase : IShilipoGameDataContainerBase
{
	private ShilipoGameDataSectionBase _0024LSb;

	public virtual void _0024cfD(ShilipoGameDataSectionBase _1)
	{
		_0024LSb = _1;
	}

	public int _0024rGE()
	{
		return _0024LSb.m_level;
	}

	public void _0024RGE(int _1)
	{
		if (_1 > 0)
		{
			_0024LSb.m_level = _1;
			_0024LSb._0024uGd();
		}
	}

	public int _0024sGE()
	{
		return _0024LSb.m_exp;
	}

	public void _0024SGE(int _1)
	{
		if (_1 >= 0)
		{
			_0024LSb.m_exp = _1;
			_0024LSb._0024uGd();
		}
	}

	public int _0024tGE()
	{
		return _0024LSb.m_gameCountToday;
	}

	public void _0024TGE(int _1)
	{
		if (_1 >= 0)
		{
			_0024LSb.m_gameCountToday = _1;
			_0024LSb._0024uGd();
		}
	}

	public int _0024uGE()
	{
		return _0024LSb.m_highestKillCount;
	}

	public void _0024UGE(int _1)
	{
		if (_1 >= 0)
		{
			_0024LSb.m_highestKillCount = _1;
			_0024LSb._0024uGd();
		}
	}

	public int _0024vGE()
	{
		return _0024LSb.m_gameInfoId;
	}

	public void _0024VGE(int _1)
	{
		_0024LSb.m_gameInfoId = _1;
		_0024LSb._0024uGd();
	}
}
