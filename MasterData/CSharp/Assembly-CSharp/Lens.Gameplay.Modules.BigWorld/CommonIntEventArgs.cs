namespace Lens.Gameplay.Modules.BigWorld;

public class CommonIntEventArgs : BaseEventArgs
{
	public int intArg;

	public override void OnReset()
	{
		intArg = 0;
		base.OnReset();
	}
}
