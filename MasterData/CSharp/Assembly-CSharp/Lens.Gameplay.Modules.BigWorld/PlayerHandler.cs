namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerHandler : AliveHandler
{
	public EventListHandler<EntityHandle, EntityHandle> onControllingEntitySwitch = new EventListHandler<EntityHandle, EntityHandle>();

	public override void OnReset()
	{
		base.OnReset();
		onControllingEntitySwitch.Clear();
	}
}
