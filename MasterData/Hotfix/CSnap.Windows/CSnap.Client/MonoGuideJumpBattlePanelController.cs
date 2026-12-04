namespace CSnap.Client;

public class MonoGuideJumpBattlePanelController : UIMonoBase
{
	public UIButton btnGuideSkipBattle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnGuideSkipBattle = GetUIObjectByIndex<UIButton>(0);
	}
}
