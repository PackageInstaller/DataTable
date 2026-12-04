namespace CSnap.Client;

public class MonoUserDecorationWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
	}
}
