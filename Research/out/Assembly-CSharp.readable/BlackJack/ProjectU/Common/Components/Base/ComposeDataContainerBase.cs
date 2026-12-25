namespace BlackJack.ProjectU.Common.Components.Base;

public class ComposeDataContainerBase : IComposeDataContainerBase
{
	protected ComposeDataSectionBase m_dsBase;

	public void _0024DTc(ComposeDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public int _0024HXe()
	{
		return m_dsBase.m_energyConsumeCount4Wakan;
	}

	public void _0024iXe(int p1)
	{
		if (p1 != 0)
		{
			m_dsBase.m_energyConsumeCount4Wakan += p1;
			m_dsBase._0024wHd();
		}
	}

	public int GetSelectedTimes()
	{
		return m_dsBase.m_selectTimes;
	}

	public void _0024jXe(int p1)
	{
		if (m_dsBase.m_selectTimes != p1)
		{
			m_dsBase.m_selectTimes = p1;
			m_dsBase._0024wHd();
		}
	}
}
