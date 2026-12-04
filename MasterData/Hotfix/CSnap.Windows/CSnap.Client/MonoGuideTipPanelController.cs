namespace CSnap.Client;

public class MonoGuideTipPanelController : UIMonoBase
{
	public UITextMeshPro txtDes;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtDes = GetUIObjectByIndex<UITextMeshPro>(0);
	}
}
