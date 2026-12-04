namespace CSnap.Client;

public class MonoBattleKillTipsPanelController : UIMonoBase
{
	public UIList_New listTips;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listTips = GetUIObjectByIndex<UIList_New>(0);
	}
}
