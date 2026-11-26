namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoPVEFieldHandler : AliveHandler
{
	public EventListHandler<EBattleFieldState, EBattleFieldState> onStateSwitchHandler = new EventListHandler<EBattleFieldState, EBattleFieldState>();
}
