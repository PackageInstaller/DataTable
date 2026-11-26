namespace Lens.Gameplay.Modules.BigWorld;

public class CommonBoolEventArgs : BaseEventArgs
{
	public bool boolArg;

	public override void OnReset()
	{
		boolArg = false;
		base.OnReset();
	}
}
