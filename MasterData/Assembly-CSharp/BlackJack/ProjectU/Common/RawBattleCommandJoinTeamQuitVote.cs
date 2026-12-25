using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandJoinTeamQuitVote : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private TeamVoteStatus _0024EhA;

	public TeamVoteStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024EhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024EhA = value;
		}
	}

	public RawBattleCommandJoinTeamQuitVote(ControllerId p1, TeamVoteStatus p2)
		: base(p1, BattleCommandType.JoinTeamQuitVote)
	{
		Status = p2;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} Status:{Status} ";
	}
}
