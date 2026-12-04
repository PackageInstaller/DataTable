namespace CSnap.Client;

public class MonoReConnectPanelController : UIMonoBase
{
	public UITextMeshPro txtWait;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtWait = GetUIObjectByIndex<UITextMeshPro>(0);
	}
}
