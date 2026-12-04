namespace CSnap.Client;

public class MonoDialoguePartScreenPanelController : UIMonoBase
{
	public UIButton btnNext;

	public UIButton btnSkip;

	public UIButton btnBlocker;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnNext = GetUIObjectByIndex<UIButton>(0);
		btnSkip = GetUIObjectByIndex<UIButton>(1);
		btnBlocker = GetUIObjectByIndex<UIButton>(2);
	}
}
