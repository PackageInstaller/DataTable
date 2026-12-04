namespace CSnap.Client;

public class MonoBuildDeckIndexWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
	}
}
