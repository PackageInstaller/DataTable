namespace BlackJack.ProjectU.Common.Components.Base;

public class TeamDataSectionBase : DataSection
{
	public bool m_stayAtTeamFlag = true;

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Team;
	}
}
