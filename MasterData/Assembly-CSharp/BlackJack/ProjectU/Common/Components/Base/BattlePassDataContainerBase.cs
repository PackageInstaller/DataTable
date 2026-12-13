namespace BlackJack.ProjectU.Common.Components.Base;

public class BattlePassDataContainerBase : IBattlePassDataContainerBase
{
	private BattlePassDataSectionBase _0024nOb;

	public virtual void _0024Zzd(BattlePassDataSectionBase _1)
	{
		_0024nOb = _1;
	}

	public int _0024Tne()
	{
		return _0024nOb.m_currBattlePassId;
	}

	public void _0024une(int _1)
	{
		_0024nOb.m_currBattlePassId = _1;
		_0024nOb._0024scd();
	}

	public int _0024Une()
	{
		return _0024nOb.m_battlePassLevel;
	}

	public void _0024vne(int _1)
	{
		_0024nOb.m_battlePassLevel = _1;
		_0024nOb._0024scd();
	}

	public int _0024Vne()
	{
		return _0024nOb.m_battlePassExp;
	}

	public void _0024wne(int _1)
	{
		_0024nOb.m_battlePassExp = _1;
		_0024nOb._0024scd();
	}

	public int _0024Wne()
	{
		return _0024nOb.m_battlePassWeeklyExp;
	}

	public void _0024xne(int _1)
	{
		_0024nOb.m_battlePassWeeklyExp = _1;
		_0024nOb._0024scd();
	}

	public int _0024Xne()
	{
		return _0024nOb.m_levelOfNormalRewardInvalid;
	}

	public void _0024yne(int _1)
	{
		_0024nOb.m_levelOfNormalRewardInvalid = _1;
		_0024nOb._0024scd();
	}

	public int _0024Yne()
	{
		return _0024nOb.m_levelOfAdvanceRewardInvalid;
	}

	public void _0024zne(int _1)
	{
		_0024nOb.m_levelOfAdvanceRewardInvalid = _1;
		_0024nOb._0024scd();
	}

	public bool _0024Zne()
	{
		return _0024nOb.m_isActivated;
	}

	public void _0024aNe(bool _1)
	{
		_0024nOb.m_isActivated = _1;
		_0024nOb._0024scd();
	}
}
