namespace CSnap.Client;

public class MonoComReturnBtnItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
	}
}
