namespace CSnap.Client;

public class MonoPublishInfoPanelController : UIMonoBase
{
	public UITextMeshPro txtLb;

	public UITextMeshPro txtPing;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtLb = GetUIObjectByIndex<UITextMeshPro>(0);
		txtPing = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
