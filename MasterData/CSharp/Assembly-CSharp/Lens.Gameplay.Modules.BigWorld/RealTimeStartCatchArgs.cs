namespace Lens.Gameplay.Modules.BigWorld;

public class RealTimeStartCatchArgs : BaseTransmitArgs
{
	public int ballType;

	public override void OnReset()
	{
		base.OnReset();
		ballType = 0;
	}
}
