namespace CSnap.Client;

public class MonoSubscribePanelController : UIMonoBase
{
	public UITextMeshPro txtSubtitle;

	public UIButton btnHint;

	public UITextMeshPro txtTitle;

	public UIList_New listTask;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtSubtitle = GetUIObjectByIndex<UITextMeshPro>(0);
		btnHint = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		listTask = GetUIObjectByIndex<UIList_New>(3);
	}
}
