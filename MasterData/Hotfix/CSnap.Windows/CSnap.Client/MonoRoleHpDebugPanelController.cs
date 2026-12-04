namespace CSnap.Client;

public class MonoRoleHpDebugPanelController : UIMonoBase
{
	public UITextMeshPro txtHpInfo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtHpInfo = GetUIObjectByIndex<UITextMeshPro>(0);
	}
}
