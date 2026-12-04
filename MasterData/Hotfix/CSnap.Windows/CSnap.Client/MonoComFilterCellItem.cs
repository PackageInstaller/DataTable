namespace CSnap.Client;

public class MonoComFilterCellItem : UIMonoBase
{
	public UITextMeshPro txtFliterGroupTitle;

	public UIList_New listFliter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtFliterGroupTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		listFliter = GetUIObjectByIndex<UIList_New>(1);
	}
}
