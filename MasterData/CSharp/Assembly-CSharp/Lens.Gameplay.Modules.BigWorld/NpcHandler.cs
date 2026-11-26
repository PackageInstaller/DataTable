namespace Lens.Gameplay.Modules.BigWorld;

public class NpcHandler : AliveHandler
{
	public EventListHandler<AlertTypeChangeInfo> onAlertStateChanged = new EventListHandler<AlertTypeChangeInfo>();

	public override void OnReset()
	{
		onAlertStateChanged.Clear();
		base.OnReset();
	}
}
