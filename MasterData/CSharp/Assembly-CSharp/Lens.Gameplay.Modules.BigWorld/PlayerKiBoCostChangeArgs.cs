namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerKiBoCostChangeArgs : BaseTransmitArgs
{
	public int changeCost;

	public override void OnReset()
	{
		base.OnReset();
		changeCost = 0;
	}
}
