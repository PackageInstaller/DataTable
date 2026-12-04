namespace CSnap.Client;

public class MonoDebugUIPanelController : UIMonoBase
{
	public UITextMeshPro txtPlayerState;

	public UITextMeshPro txtBuff;

	public UITextMeshPro txtPassive;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtPlayerState = GetUIObjectByIndex<UITextMeshPro>(0);
		txtBuff = GetUIObjectByIndex<UITextMeshPro>(1);
		txtPassive = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
