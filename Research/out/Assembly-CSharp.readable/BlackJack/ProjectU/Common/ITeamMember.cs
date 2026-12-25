namespace BlackJack.ProjectU.Common;

public interface ITeamMember
{
	string UserId { get; }

	int Position { get; set; }
}
