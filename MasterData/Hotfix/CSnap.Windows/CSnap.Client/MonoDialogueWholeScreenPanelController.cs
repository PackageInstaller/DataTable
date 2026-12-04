namespace CSnap.Client;

public class MonoDialogueWholeScreenPanelController : UIMonoBase
{
	public UITextMeshPro txtMain;

	public UIButton btnNext;

	public UIButton btnSkip;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtMain = GetUIObjectByIndex<UITextMeshPro>(0);
		btnNext = GetUIObjectByIndex<UIButton>(1);
		btnSkip = GetUIObjectByIndex<UIButton>(2);
	}
}
