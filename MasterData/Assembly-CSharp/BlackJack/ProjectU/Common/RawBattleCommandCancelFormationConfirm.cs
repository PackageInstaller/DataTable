namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCancelFormationConfirm : AbstractRawBattleCommand
{
	public RawBattleCommandCancelFormationConfirm(ControllerId _1)
		: base(_1, BattleCommandType.CancelFormationConfirm)
	{
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()}";
	}
}
