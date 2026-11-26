namespace Lens.Gameplay.Modules.BigWorld;

public class BattleFieldHandler : AliveHandler
{
	public EventListHandler<EBattlerServerFinishType> onServerEndHandler = new EventListHandler<EBattlerServerFinishType>();

	public EventListHandler<int> onEndHandler = new EventListHandler<int>();
}
