namespace Lens.Gameplay.Modules.BigWorld;

public class TriggerSignalBehaviorArgs : BaseTransmitArgs
{
	public int sourceId;

	public override void OnReset()
	{
		sourceId = 0;
	}
}
