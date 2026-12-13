namespace BlackJack.ProjectU.Common;

public class RawBattleCommandStartTeamQuitVote : AbstractRawBattleCommand
{
	public RawBattleCommandStartTeamQuitVote(ControllerId _1)
		: base(_1, BattleCommandType.StartTeamQuitVote)
	{
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()}";
	}
}
