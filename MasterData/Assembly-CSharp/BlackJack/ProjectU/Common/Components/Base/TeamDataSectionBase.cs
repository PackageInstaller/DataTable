namespace BlackJack.ProjectU.Common.Components.Base;

public class TeamDataSectionBase : DataSection
{
	public bool m_stayAtTeamFlag = true;

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Team;
	}
}
