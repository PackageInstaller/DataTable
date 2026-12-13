namespace BlackJack.ProjectU.Common;

public class AbstractRawBattleCommand : IRawBattleCommand
{
	private readonly ControllerId _0024ygA;

	private readonly BattleCommandType _0024YgA;

	protected AbstractRawBattleCommand(ControllerId _1, BattleCommandType _1)
	{
		_0024ygA = _1;
		_0024YgA = _1;
	}

	public ControllerId _0024OHd()
	{
		return _0024ygA;
	}

	public BattleCommandType _0024pHd()
	{
		return _0024YgA;
	}
}
