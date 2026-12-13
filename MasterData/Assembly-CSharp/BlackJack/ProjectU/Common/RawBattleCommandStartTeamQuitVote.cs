namespace BlackJack.ProjectU.Common;

public class RawBattleCommandStartTeamQuitVote : AbstractRawBattleCommand
{
	public RawBattleCommandStartTeamQuitVote(ControllerId _1)
		: base(_1, BattleCommandType.StartTeamQuitVote)
	{
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()}";
	}
}
