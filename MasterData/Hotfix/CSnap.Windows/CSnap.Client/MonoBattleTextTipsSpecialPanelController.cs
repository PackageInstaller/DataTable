namespace CSnap.Client;

public class MonoBattleTextTipsSpecialPanelController : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
	}
}
