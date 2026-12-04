namespace CSnap.Client;

public class MonoStoreLotteryObtainPanelController : UIMonoBase
{
	public UIButton btnClose;

	public UIScrollView scrollReward;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		scrollReward = GetUIObjectByIndex<UIScrollView>(1);
	}
}
