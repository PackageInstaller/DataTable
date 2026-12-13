namespace BlackJack.ProjectU.Common;

public class BattleCommand : IBattleCommand, IRawBattleCommand
{
	private readonly IRawBattleCommand _0024xgA;

	private readonly int _0024XgA;

	public BattleCommand(IRawBattleCommand _1, int _1)
	{
		_0024xgA = _1;
		_0024XgA = _1;
	}

	public ControllerId _0024OHd()
	{
		return _0024xgA._0024OHd();
	}

	public BattleCommandType _0024pHd()
	{
		return _0024xgA._0024pHd();
	}

	public IRawBattleCommand _0024PHd()
	{
		return _0024xgA;
	}

	public int _0024qHd()
	{
		return _0024XgA;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} StepNum:{_0024qHd()}";
	}
}
