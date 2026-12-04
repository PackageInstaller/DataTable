namespace CSnap.Client;

public class MonoActivityLimitedDropMsgTemplatePanelController : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDesc;

	public UIButton btnHint;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(1);
		btnHint = GetUIObjectByIndex<UIButton>(2);
	}
}
