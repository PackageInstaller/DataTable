namespace CSnap.Client;

public class MonoSkinOtherJumpWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
	}
}
