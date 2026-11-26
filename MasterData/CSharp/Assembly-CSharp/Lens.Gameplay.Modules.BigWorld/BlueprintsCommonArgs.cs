namespace Lens.Gameplay.Modules.BigWorld;

public class BlueprintsCommonArgs : BaseEventArgs
{
	public EntityHandle aliveEntity;

	public int commonParam;

	public int eventId;

	public override void OnReset()
	{
		aliveEntity = null;
		commonParam = 0;
		eventId = -1;
		base.OnReset();
	}
}
