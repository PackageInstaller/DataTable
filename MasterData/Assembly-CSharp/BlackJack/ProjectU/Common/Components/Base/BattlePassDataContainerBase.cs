namespace BlackJack.ProjectU.Common.Components.Base;

public class BattlePassDataContainerBase : IBattlePassDataContainerBase
{
	private BattlePassDataSectionBase _0024JRb;

	public virtual void _0024xeD(BattlePassDataSectionBase _1)
	{
		_0024JRb = _1;
	}

	public int _0024NTe()
	{
		return _0024JRb.m_currBattlePassId;
	}

	public void _0024oTe(int _1)
	{
		_0024JRb.m_currBattlePassId = _1;
		_0024JRb._0024uGd();
	}

	public int _0024OTe()
	{
		return _0024JRb.m_battlePassLevel;
	}

	public void _0024pTe(int _1)
	{
		_0024JRb.m_battlePassLevel = _1;
		_0024JRb._0024uGd();
	}

	public int _0024PTe()
	{
		return _0024JRb.m_battlePassExp;
	}

	public void _0024qTe(int _1)
	{
		_0024JRb.m_battlePassExp = _1;
		_0024JRb._0024uGd();
	}

	public int _0024QTe()
	{
		return _0024JRb.m_battlePassWeeklyExp;
	}

	public void _0024rTe(int _1)
	{
		_0024JRb.m_battlePassWeeklyExp = _1;
		_0024JRb._0024uGd();
	}

	public int _0024RTe()
	{
		return _0024JRb.m_levelOfNormalRewardInvalid;
	}

	public void _0024sTe(int _1)
	{
		_0024JRb.m_levelOfNormalRewardInvalid = _1;
		_0024JRb._0024uGd();
	}

	public int _0024STe()
	{
		return _0024JRb.m_levelOfAdvanceRewardInvalid;
	}

	public void _0024tTe(int _1)
	{
		_0024JRb.m_levelOfAdvanceRewardInvalid = _1;
		_0024JRb._0024uGd();
	}

	public bool _0024TTe()
	{
		return _0024JRb.m_isActivated;
	}

	public void _0024uTe(bool _1)
	{
		_0024JRb.m_isActivated = _1;
		_0024JRb._0024uGd();
	}
}
