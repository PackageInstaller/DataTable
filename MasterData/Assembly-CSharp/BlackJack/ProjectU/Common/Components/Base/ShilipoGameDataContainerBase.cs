namespace BlackJack.ProjectU.Common.Components.Base;

public class ShilipoGameDataContainerBase : IShilipoGameDataContainerBase
{
	private ShilipoGameDataSectionBase _0024itb;

	public virtual void _0024egD(ShilipoGameDataSectionBase p1)
	{
		_0024itb = p1;
	}

	public int _0024HiE()
	{
		return _0024itb.m_level;
	}

	public void _0024iiE(int p1)
	{
		if (p1 > 0)
		{
			_0024itb.m_level = p1;
			_0024itb._0024wHd();
		}
	}

	public int _0024IiE()
	{
		return _0024itb.m_exp;
	}

	public void _0024jiE(int p1)
	{
		if (p1 >= 0)
		{
			_0024itb.m_exp = p1;
			_0024itb._0024wHd();
		}
	}

	public int _0024JiE()
	{
		return _0024itb.m_gameCountToday;
	}

	public void _0024kiE(int p1)
	{
		if (p1 >= 0)
		{
			_0024itb.m_gameCountToday = p1;
			_0024itb._0024wHd();
		}
	}

	public int _0024KiE()
	{
		return _0024itb.m_highestKillCount;
	}

	public void _0024liE(int p1)
	{
		if (p1 >= 0)
		{
			_0024itb.m_highestKillCount = p1;
			_0024itb._0024wHd();
		}
	}

	public int _0024LiE()
	{
		return _0024itb.m_gameInfoId;
	}

	public void _0024miE(int p1)
	{
		_0024itb.m_gameInfoId = p1;
		_0024itb._0024wHd();
	}
}
