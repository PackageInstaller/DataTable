namespace CSnap.Client;

public class MonoLaunchActivityStoreWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public UIScrollView scrollItem;

	public UITextMeshPro txtTime;

	public UIButton btnGo;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
		scrollItem = GetUIObjectByIndex<UIScrollView>(11);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(12);
		btnGo = GetUIObjectByIndex<UIButton>(13);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(14);
	}
}
