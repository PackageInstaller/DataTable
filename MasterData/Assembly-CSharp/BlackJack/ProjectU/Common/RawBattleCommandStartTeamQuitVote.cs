namespace BlackJack.ProjectU.Common;

public class RawBattleCommandStartTeamQuitVote : AbstractRawBattleCommand
{
	public RawBattleCommandStartTeamQuitVote(ControllerId p1)
		: base(p1, BattleCommandType.StartTeamQuitVote)
	{
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()}";
	}
}
