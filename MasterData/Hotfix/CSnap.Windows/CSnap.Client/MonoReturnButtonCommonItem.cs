namespace CSnap.Client;

public class MonoReturnButtonCommonItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UIButton btnInfo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		btnInfo = GetUIObjectByIndex<UIButton>(1);
	}
}
