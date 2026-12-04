namespace CSnap.Client;

public class MonoDamageDebugPanelController : UIMonoBase
{
	public UITextMeshPro txtFrom;

	public UITextMeshPro txtTo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtFrom = GetUIObjectByIndex<UITextMeshPro>(0);
		txtTo = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
