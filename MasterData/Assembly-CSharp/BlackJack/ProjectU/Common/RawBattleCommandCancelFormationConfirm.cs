namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCancelFormationConfirm : AbstractRawBattleCommand
{
	public RawBattleCommandCancelFormationConfirm(ControllerId p1)
		: base(p1, BattleCommandType.CancelFormationConfirm)
	{
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()}";
	}
}
