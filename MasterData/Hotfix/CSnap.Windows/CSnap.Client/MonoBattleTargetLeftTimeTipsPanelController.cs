namespace CSnap.Client;

public class MonoBattleTargetLeftTimeTipsPanelController : UIMonoBase
{
	public UITextMeshPro txtTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTime = GetUIObjectByIndex<UITextMeshPro>(0);
	}
}
