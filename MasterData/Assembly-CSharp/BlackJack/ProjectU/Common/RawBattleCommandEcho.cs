namespace BlackJack.ProjectU.Common;

public class RawBattleCommandEcho : AbstractRawBattleCommand
{
	public RawBattleCommandEcho(ControllerId _1)
		: base(_1, BattleCommandType.Echo)
	{
	}
}
