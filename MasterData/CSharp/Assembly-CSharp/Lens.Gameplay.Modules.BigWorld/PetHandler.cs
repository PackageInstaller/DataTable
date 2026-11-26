namespace Lens.Gameplay.Modules.BigWorld;

public class PetHandler : AliveHandler
{
	public EventListHandler onFinishCaress = new EventListHandler();

	public EventListHandler<EntityHandle, bool> onFinishPuzzle;

	public override void OnReset()
	{
		base.OnReset();
		onFinishCaress.Clear();
		onFinishPuzzle?.Clear();
	}
}
