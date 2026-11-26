namespace Lens.Gameplay.Modules.BigWorld;

public class SwitchRailTransmitArgs : BaseTransmitArgs
{
	public int switchRailId;

	public int switchPointId;

	public override void OnReset()
	{
		base.OnReset();
		switchRailId = -1;
		switchPointId = -1;
	}
}
