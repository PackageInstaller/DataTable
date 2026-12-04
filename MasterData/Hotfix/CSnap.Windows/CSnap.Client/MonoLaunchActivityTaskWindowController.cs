namespace CSnap.Client;

public class MonoLaunchActivityTaskWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public UISelectScrollView scrollLeftTab;

	public UIScrollView scrollTask;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
		scrollLeftTab = GetUIObjectByIndex<UISelectScrollView>(11);
		scrollTask = GetUIObjectByIndex<UIScrollView>(12);
	}
}
