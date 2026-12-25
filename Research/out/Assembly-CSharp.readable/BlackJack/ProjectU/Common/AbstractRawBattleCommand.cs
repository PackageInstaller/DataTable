namespace BlackJack.ProjectU.Common;

public class AbstractRawBattleCommand : IRawBattleCommand
{
	private readonly ControllerId _0024qGA;

	private readonly BattleCommandType _0024QGA;

	protected AbstractRawBattleCommand(ControllerId p1, BattleCommandType p2)
	{
		_0024qGA = p1;
		_0024QGA = p2;
	}

	public ControllerId _0024QId()
	{
		return _0024qGA;
	}

	public BattleCommandType _0024rId()
	{
		return _0024QGA;
	}
}
