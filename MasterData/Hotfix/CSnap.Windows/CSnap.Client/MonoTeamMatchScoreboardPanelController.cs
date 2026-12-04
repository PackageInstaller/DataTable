using UnityEngine;

namespace CSnap.Client;

public class MonoTeamMatchScoreboardPanelController : UIMonoBase
{
	public Transform BattlePvpTeamHeadItem;

	public UITextMeshPro txtLeftScore;

	public UITextMeshPro txtRightScore;

	public UITextMeshPro txtTarget;

	public UITextMeshPro txtTime;

	public UIButton btnDetail;

	public override void RegisterUI()
	{
		base.RegisterUI();
		BattlePvpTeamHeadItem = GetUIObjectByIndex<Transform>(0);
		txtLeftScore = GetUIObjectByIndex<UITextMeshPro>(10);
		txtRightScore = GetUIObjectByIndex<UITextMeshPro>(11);
		txtTarget = GetUIObjectByIndex<UITextMeshPro>(12);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(13);
		btnDetail = GetUIObjectByIndex<UIButton>(14);
	}
}
