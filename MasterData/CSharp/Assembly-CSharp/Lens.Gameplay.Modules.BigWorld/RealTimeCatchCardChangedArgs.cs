namespace Lens.Gameplay.Modules.BigWorld;

public class RealTimeCatchCardChangedArgs : BaseTransmitArgs
{
	public int ballType;

	public uint catchBallId;

	public override void OnReset()
	{
		base.OnReset();
		ballType = 0;
		catchBallId = 0u;
	}
}
