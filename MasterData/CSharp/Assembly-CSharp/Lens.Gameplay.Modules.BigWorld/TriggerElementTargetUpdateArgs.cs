namespace Lens.Gameplay.Modules.BigWorld;

public class TriggerElementTargetUpdateArgs : BaseEventArgs
{
	public int heroEntityId;

	public int petEntityId;

	public override void OnReset()
	{
		heroEntityId = 0;
		petEntityId = 0;
		base.OnReset();
	}
}
