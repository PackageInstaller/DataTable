namespace Lens.Gameplay.Modules.BigWorld;

public class GenericFloatTransmitArgs : BaseTransmitArgs
{
	public float value;

	public override void OnReset()
	{
		value = 0f;
	}
}
