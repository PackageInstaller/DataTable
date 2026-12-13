namespace BlackJack.ProjectU.Common.Components.Base;

public class TeamDataContainerBase : ITeamDataContainerBase
{
	protected TeamDataSectionBase m_dsBase;

	public void _0024iPc(TeamDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024JcE()
	{
		return m_dsBase.m_stayAtTeamFlag;
	}

	public void _0024kcE(bool _1)
	{
		if (m_dsBase.m_stayAtTeamFlag != _1)
		{
			m_dsBase.m_stayAtTeamFlag = _1;
			m_dsBase._0024scd();
		}
	}
}
