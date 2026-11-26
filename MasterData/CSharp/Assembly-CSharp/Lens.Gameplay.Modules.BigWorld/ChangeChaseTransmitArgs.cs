namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeChaseTransmitArgs : BaseTransmitArgs
{
	public bool chasing;

	public override void OnReset()
	{
		base.OnReset();
		chasing = false;
	}
}
