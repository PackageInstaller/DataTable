using UnityEngine;

namespace CSnap.Client;

public class MonoServerLaunchInvitePanelController : UIMonoBase
{
	public UITextMeshPro txtHint;

	public UITextMeshPro txtEndTime;

	public UIButton btnCheck;

	public UIButton btnGet;

	public GameObject goNormal;

	public UITextMeshPro txtInviteHint;

	public UITextMeshPro txtNormalNum;

	public GameObject goCanGet;

	public UITextMeshPro txtGetNum;

	public UITextMeshPro txtTeam;

	public UIList_New listInvite;

	public UITextMeshPro txtCode;

	public UIButton btnCopy;

	public UIButton btnShare;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtHint = GetUIObjectByIndex<UITextMeshPro>(0);
		txtEndTime = GetUIObjectByIndex<UITextMeshPro>(1);
		btnCheck = GetUIObjectByIndex<UIButton>(2);
		btnGet = GetUIObjectByIndex<UIButton>(3);
		goNormal = GetUIObjectByIndex<Transform>(4).gameObject;
		txtInviteHint = GetUIObjectByIndex<UITextMeshPro>(5);
		txtNormalNum = GetUIObjectByIndex<UITextMeshPro>(6);
		goCanGet = GetUIObjectByIndex<Transform>(7).gameObject;
		txtGetNum = GetUIObjectByIndex<UITextMeshPro>(8);
		txtTeam = GetUIObjectByIndex<UITextMeshPro>(9);
		listInvite = GetUIObjectByIndex<UIList_New>(10);
		txtCode = GetUIObjectByIndex<UITextMeshPro>(36);
		btnCopy = GetUIObjectByIndex<UIButton>(37);
		btnShare = GetUIObjectByIndex<UIButton>(38);
	}
}
