namespace BlackJack.ProjectU.Common.Components.Base;

public class TeamDataContainerBase : ITeamDataContainerBase
{
	protected TeamDataSectionBase m_dsBase;

	public void _0024cTc(TeamDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024sIE()
	{
		return m_dsBase.m_stayAtTeamFlag;
	}

	public void _0024SIE(bool _1)
	{
		if (m_dsBase.m_stayAtTeamFlag != _1)
		{
			m_dsBase.m_stayAtTeamFlag = _1;
			m_dsBase._0024uGd();
		}
	}
}
