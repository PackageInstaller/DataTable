namespace CSnap.Client;

public class MonoPlayerLvUpPanelController : UIMonoBase
{
	public UIButton btnCloseUI;

	public UITextMeshPro txtNewLv;

	public UITextMeshPro txtOldLv;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnCloseUI = GetUIObjectByIndex<UIButton>(0);
		txtNewLv = GetUIObjectByIndex<UITextMeshPro>(1);
		txtOldLv = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
