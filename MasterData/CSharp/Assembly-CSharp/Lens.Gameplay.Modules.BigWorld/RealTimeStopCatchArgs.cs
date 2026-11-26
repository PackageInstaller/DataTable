namespace Lens.Gameplay.Modules.BigWorld;

public class RealTimeStopCatchArgs : BaseTransmitArgs
{
	public bool isForceExit;

	public override void OnReset()
	{
		base.OnReset();
		isForceExit = false;
	}
}
