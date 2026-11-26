namespace Lens.Gameplay.Modules.BigWorld;

public class GenericBoolTransmitArgs : BaseTransmitArgs
{
	public bool value;

	public override void OnReset()
	{
		value = false;
		base.OnReset();
	}
}
