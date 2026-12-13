namespace BlackJack.ProjectU.Common.Components.Base;

public class ComposeDataContainerBase : IComposeDataContainerBase
{
	protected ComposeDataSectionBase m_dsBase;

	public void _0024JSc(ComposeDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024Swe()
	{
		return m_dsBase.m_energyConsumeCount4Wakan;
	}

	public void _0024twe(int _1)
	{
		if (_1 != 0)
		{
			m_dsBase.m_energyConsumeCount4Wakan += _1;
			m_dsBase._0024uGd();
		}
	}

	public int _0024Twe()
	{
		return m_dsBase.m_selectTimes;
	}

	public void _0024uwe(int _1)
	{
		if (m_dsBase.m_selectTimes != _1)
		{
			m_dsBase.m_selectTimes = _1;
			m_dsBase._0024uGd();
		}
	}
}
