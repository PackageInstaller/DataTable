namespace Lens.Gameplay.Modules.BigWorld;

public class HeroLeaveEventArgs : BaseEventArgs
{
	public bool isLeaveStart;

	public override void OnReset()
	{
		isLeaveStart = false;
		base.OnReset();
	}
}
