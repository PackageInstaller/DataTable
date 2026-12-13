namespace BlackJack.ProjectU.Common.Components.Base;

public class ComposeDataContainerBase : IComposeDataContainerBase
{
	protected ComposeDataSectionBase m_dsBase;

	public void _0024ROc(ComposeDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024YPe()
	{
		return m_dsBase.m_energyConsumeCount4Wakan;
	}

	public void _0024zPe(int _1)
	{
		if (_1 != 0)
		{
			m_dsBase.m_energyConsumeCount4Wakan += _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024ZPe()
	{
		return m_dsBase.m_selectTimes;
	}

	public void _0024aqe(int _1)
	{
		if (m_dsBase.m_selectTimes != _1)
		{
			m_dsBase.m_selectTimes = _1;
			m_dsBase._0024scd();
		}
	}
}
