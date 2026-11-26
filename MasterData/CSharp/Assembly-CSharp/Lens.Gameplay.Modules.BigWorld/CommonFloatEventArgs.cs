namespace Lens.Gameplay.Modules.BigWorld;

public class CommonFloatEventArgs : BaseEventArgs
{
	public float floatArg;

	public override void OnReset()
	{
		floatArg = 0f;
		base.OnReset();
	}
}
