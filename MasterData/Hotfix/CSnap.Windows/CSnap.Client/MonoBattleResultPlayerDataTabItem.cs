namespace CSnap.Client;

public class MonoBattleResultPlayerDataTabItem : UIMonoBase
{
	public UITextMeshPro txtTitleName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitleName = GetUIObjectByIndex<UITextMeshPro>(0);
	}
}
