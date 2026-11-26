namespace Lens.Gameplay.Modules.BigWorld;

public class WorldItemSwitchGroupStateChangeArgs : BaseEventArgs
{
	public bool isOn;

	public override void OnReset()
	{
		isOn = false;
		base.OnReset();
	}
}
