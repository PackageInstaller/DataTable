namespace CSnap.Client;

public class MonoGoldRushScorePanelController : UIMonoBase
{
	public UITextMeshPro txtCurScore;

	public UITextMeshPro txtTime;

	public UIList listOtherTeamScore;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtCurScore = GetUIObjectByIndex<UITextMeshPro>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
		listOtherTeamScore = GetUIObjectByIndex<UIList>(2);
	}
}
