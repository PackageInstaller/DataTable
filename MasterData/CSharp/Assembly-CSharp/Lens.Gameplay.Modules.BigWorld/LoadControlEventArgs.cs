namespace Lens.Gameplay.Modules.BigWorld;

public class LoadControlEventArgs : BaseEventArgs
{
	public int pageType;

	public bool isOpen;

	public override void OnReset()
	{
		pageType = 0;
		isOpen = false;
		base.OnReset();
	}
}
