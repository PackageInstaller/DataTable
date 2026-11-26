namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeBuffEventArgs : BaseEventArgs
{
	public EBuffState buffState;

	public override void OnReset()
	{
		buffState = EBuffState.None;
		base.OnReset();
	}
}
