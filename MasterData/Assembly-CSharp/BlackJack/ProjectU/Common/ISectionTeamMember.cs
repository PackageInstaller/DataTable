namespace BlackJack.ProjectU.Common;

public interface ISectionTeamMember : ITeamMember
{
	TeamSummary Summary { get; set; }

	bool IsReady { get; set; }
}
