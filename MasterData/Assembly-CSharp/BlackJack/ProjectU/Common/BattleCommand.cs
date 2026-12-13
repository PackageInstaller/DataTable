namespace BlackJack.ProjectU.Common;

public class BattleCommand : IBattleCommand, IRawBattleCommand
{
	private readonly IRawBattleCommand _0024ugA;

	private readonly int _0024UgA;

	public BattleCommand(IRawBattleCommand _1, int _1)
	{
		_0024ugA = _1;
		_0024UgA = _1;
	}

	public ControllerId _0024Mdd()
	{
		return _0024ugA._0024Mdd();
	}

	public BattleCommandType _0024ndd()
	{
		return _0024ugA._0024ndd();
	}

	public IRawBattleCommand _0024Ndd()
	{
		return _0024ugA;
	}

	public int _0024odd()
	{
		return _0024UgA;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} StepNum:{_0024odd()}";
	}
}
