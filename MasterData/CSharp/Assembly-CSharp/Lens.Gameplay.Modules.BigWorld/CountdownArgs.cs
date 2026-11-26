namespace Lens.Gameplay.Modules.BigWorld;

public class CountdownArgs : BaseTransmitArgs
{
	public long endTime;

	public override void OnReset()
	{
		endTime = 0L;
		base.OnReset();
	}
}
