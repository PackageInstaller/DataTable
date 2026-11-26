namespace Lens.Gameplay.Modules.BigWorld;

public class CancelAITypedRouteArgs : BaseTransmitArgs
{
	public int RequestId;

	public override void OnReset()
	{
		RequestId = 0;
	}
}
