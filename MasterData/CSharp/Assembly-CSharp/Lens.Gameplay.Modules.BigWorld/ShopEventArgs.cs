namespace Lens.Gameplay.Modules.BigWorld;

public class ShopEventArgs : BaseEventArgs
{
	public bool bShow;

	public override void OnReset()
	{
		base.OnReset();
		bShow = false;
	}
}
