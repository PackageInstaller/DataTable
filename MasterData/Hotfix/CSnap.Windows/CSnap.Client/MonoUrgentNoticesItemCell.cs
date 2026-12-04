namespace CSnap.Client;

public class MonoUrgentNoticesItemCell : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtContent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtContent = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
