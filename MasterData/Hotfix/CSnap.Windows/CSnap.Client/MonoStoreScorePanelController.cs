namespace CSnap.Client;

public class MonoStoreScorePanelController : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDesc;

	public UIButton btnNext;

	public UITextMeshPro txtNext;

	public UIButton btnGo;

	public UITextMeshPro txtGo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(1);
		btnNext = GetUIObjectByIndex<UIButton>(2);
		txtNext = GetUIObjectByIndex<UITextMeshPro>(3);
		btnGo = GetUIObjectByIndex<UIButton>(4);
		txtGo = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}
