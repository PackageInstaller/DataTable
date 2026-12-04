namespace CSnap.Client;

public class MonoLotteryPkpOpenPanelController : UIMonoBase
{
	public UITextMeshPro txtName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtName = GetUIObjectByIndex<UITextMeshPro>(0);
	}
}
