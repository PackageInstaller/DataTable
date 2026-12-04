using UnityEngine;

namespace CSnap.Client;

public class MonoSurrenderVotePanelController : UIMonoBase
{
	public UILayoutGroup layoutMainBox;

	public UIList_New listPlayer;

	public GameObject goVote;

	public UIButton btnYes;

	public UITextMeshPro txtNeedVote;

	public UIButton btnNo;

	public UITextMeshPro txtNo;

	public GameObject goVoted;

	public UITextMeshPro txtVoting;

	public override void RegisterUI()
	{
		base.RegisterUI();
		layoutMainBox = GetUIObjectByIndex<UILayoutGroup>(0);
		listPlayer = GetUIObjectByIndex<UIList_New>(1);
		goVote = GetUIObjectByIndex<Transform>(2).gameObject;
		btnYes = GetUIObjectByIndex<UIButton>(3);
		txtNeedVote = GetUIObjectByIndex<UITextMeshPro>(4);
		btnNo = GetUIObjectByIndex<UIButton>(5);
		txtNo = GetUIObjectByIndex<UITextMeshPro>(6);
		goVoted = GetUIObjectByIndex<Transform>(7).gameObject;
		txtVoting = GetUIObjectByIndex<UITextMeshPro>(8);
	}
}
