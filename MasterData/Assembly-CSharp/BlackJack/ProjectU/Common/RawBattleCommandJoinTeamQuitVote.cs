using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandJoinTeamQuitVote : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private TeamVoteStatus _0024JGA;

	public TeamVoteStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024JGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024JGA = value;
		}
	}

	public RawBattleCommandJoinTeamQuitVote(ControllerId _1, TeamVoteStatus _1)
		: base(_1, BattleCommandType.JoinTeamQuitVote)
	{
		Status = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} Status:{Status} ";
	}
}
