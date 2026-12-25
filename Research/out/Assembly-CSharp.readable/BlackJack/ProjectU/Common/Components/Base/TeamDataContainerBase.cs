namespace BlackJack.ProjectU.Common.Components.Base;

public class TeamDataContainerBase : ITeamDataContainerBase
{
	protected TeamDataSectionBase m_dsBase;

	public void _0024Wuc(TeamDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public bool _0024IkE()
	{
		return m_dsBase.m_stayAtTeamFlag;
	}

	public void _0024jkE(bool p1)
	{
		if (m_dsBase.m_stayAtTeamFlag != p1)
		{
			m_dsBase.m_stayAtTeamFlag = p1;
			m_dsBase._0024wHd();
		}
	}
}
