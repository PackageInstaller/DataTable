namespace BlackJack.ProjectU.Common.Components.Base;

public class BattlePassDataContainerBase : IBattlePassDataContainerBase
{
	private BattlePassDataSectionBase _0024gsb;

	public virtual void _0024zfD(BattlePassDataSectionBase p1)
	{
		_0024gsb = p1;
	}

	public int _0024Cve()
	{
		return _0024gsb.m_currBattlePassId;
	}

	public void _0024dve(int p1)
	{
		_0024gsb.m_currBattlePassId = p1;
		_0024gsb._0024wHd();
	}

	public int _0024Dve()
	{
		return _0024gsb.m_battlePassLevel;
	}

	public void _0024eve(int p1)
	{
		_0024gsb.m_battlePassLevel = p1;
		_0024gsb._0024wHd();
	}

	public int _0024Eve()
	{
		return _0024gsb.m_battlePassExp;
	}

	public void _0024fve(int p1)
	{
		_0024gsb.m_battlePassExp = p1;
		_0024gsb._0024wHd();
	}

	public int _0024Fve()
	{
		return _0024gsb.m_battlePassWeeklyExp;
	}

	public void _0024gve(int p1)
	{
		_0024gsb.m_battlePassWeeklyExp = p1;
		_0024gsb._0024wHd();
	}

	public int _0024Gve()
	{
		return _0024gsb.m_levelOfNormalRewardInvalid;
	}

	public void _0024hve(int p1)
	{
		_0024gsb.m_levelOfNormalRewardInvalid = p1;
		_0024gsb._0024wHd();
	}

	public int _0024Hve()
	{
		return _0024gsb.m_levelOfAdvanceRewardInvalid;
	}

	public void _0024ive(int p1)
	{
		_0024gsb.m_levelOfAdvanceRewardInvalid = p1;
		_0024gsb._0024wHd();
	}

	public bool _0024Ive()
	{
		return _0024gsb.m_isActivated;
	}

	public void _0024jve(bool p1)
	{
		_0024gsb.m_isActivated = p1;
		_0024gsb._0024wHd();
	}
}
