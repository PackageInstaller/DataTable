namespace BlackJack.ProjectU.Common;

public class RawBattleCommandEcho : AbstractRawBattleCommand
{
	public RawBattleCommandEcho(ControllerId p1)
		: base(p1, BattleCommandType.Echo)
	{
	}
}
