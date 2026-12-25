namespace BlackJack.ProjectU.Common;

public class BattleCommand : IBattleCommand, IRawBattleCommand
{
	private readonly IRawBattleCommand _0024pGA;

	private readonly int _0024PGA;

	public BattleCommand(IRawBattleCommand p1, int p2)
	{
		_0024pGA = p1;
		_0024PGA = p2;
	}

	public ControllerId _0024QId()
	{
		return _0024pGA._0024QId();
	}

	public BattleCommandType _0024rId()
	{
		return _0024pGA._0024rId();
	}

	public IRawBattleCommand _0024RId()
	{
		return _0024pGA;
	}

	public int _0024sId()
	{
		return _0024PGA;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} StepNum:{_0024sId()}";
	}
}
