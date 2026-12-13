namespace BlackJack.ProjectU.Common.Components.Base;

public class ShilipoGameDataContainerBase : IShilipoGameDataContainerBase
{
	private ShilipoGameDataSectionBase _0024pPb;

	public virtual void _0024EaD(ShilipoGameDataSectionBase _1)
	{
		_0024pPb = _1;
	}

	public int _0024IaE()
	{
		return _0024pPb.m_level;
	}

	public void _0024jaE(int _1)
	{
		if (_1 > 0)
		{
			_0024pPb.m_level = _1;
			_0024pPb._0024scd();
		}
	}

	public int _0024JaE()
	{
		return _0024pPb.m_exp;
	}

	public void _0024kaE(int _1)
	{
		if (_1 >= 0)
		{
			_0024pPb.m_exp = _1;
			_0024pPb._0024scd();
		}
	}

	public int _0024KaE()
	{
		return _0024pPb.m_gameCountToday;
	}

	public void _0024laE(int _1)
	{
		if (_1 >= 0)
		{
			_0024pPb.m_gameCountToday = _1;
			_0024pPb._0024scd();
		}
	}

	public int _0024LaE()
	{
		return _0024pPb.m_highestKillCount;
	}

	public void _0024maE(int _1)
	{
		if (_1 >= 0)
		{
			_0024pPb.m_highestKillCount = _1;
			_0024pPb._0024scd();
		}
	}

	public int _0024MaE()
	{
		return _0024pPb.m_gameInfoId;
	}

	public void _0024naE(int _1)
	{
		_0024pPb.m_gameInfoId = _1;
		_0024pPb._0024scd();
	}
}
