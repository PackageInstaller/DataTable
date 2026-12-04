namespace CSnap.Client;

public class MonoBPLvUpPanelController : UIMonoBase
{
	public UIButton btnBg;

	public UITextMeshPro txtLv;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<UIButton>(0);
		txtLv = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
