using UnityEngine;

namespace CSnap.Client;

public class MonoServerLaunchInviteCellItem : UIMonoBase
{
	public GameObject goDone;

	public UITextMeshPro txtSingleDoneNum;

	public UITextMeshPro txtTeamDoneNum;

	public GameObject goNormal;

	public UITextMeshPro txtInviteNum;

	public UITextMeshPro txtSingleNum;

	public UITextMeshPro txtTeamNum;

	public Transform transSingleComItem;

	public Transform transTeamComItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goDone = GetUIObjectByIndex<Transform>(0).gameObject;
		txtSingleDoneNum = GetUIObjectByIndex<UITextMeshPro>(1);
		txtTeamDoneNum = GetUIObjectByIndex<UITextMeshPro>(2);
		goNormal = GetUIObjectByIndex<Transform>(3).gameObject;
		txtInviteNum = GetUIObjectByIndex<UITextMeshPro>(4);
		txtSingleNum = GetUIObjectByIndex<UITextMeshPro>(5);
		txtTeamNum = GetUIObjectByIndex<UITextMeshPro>(6);
		transSingleComItem = GetUIObjectByIndex<Transform>(7);
		transTeamComItem = GetUIObjectByIndex<Transform>(20);
	}
}
