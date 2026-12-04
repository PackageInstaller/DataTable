namespace CSnap.Client;

public class MonoComSysTitleItem : UIMonoBase
{
	public UIButton btnInfo;

	public UITextMeshPro txtTitle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnInfo = GetUIObjectByIndex<UIButton>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
