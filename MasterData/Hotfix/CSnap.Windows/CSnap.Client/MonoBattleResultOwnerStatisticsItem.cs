namespace CSnap.Client;

public class MonoBattleResultOwnerStatisticsItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtValue;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtValue = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
