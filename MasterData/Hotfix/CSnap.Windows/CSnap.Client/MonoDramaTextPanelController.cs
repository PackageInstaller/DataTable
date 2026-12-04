namespace CSnap.Client;

public class MonoDramaTextPanelController : UIMonoBase
{
	public UITextMeshPro txtMain;

	public UIButton btnNext;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtMain = GetUIObjectByIndex<UITextMeshPro>(0);
		btnNext = GetUIObjectByIndex<UIButton>(1);
	}
}
