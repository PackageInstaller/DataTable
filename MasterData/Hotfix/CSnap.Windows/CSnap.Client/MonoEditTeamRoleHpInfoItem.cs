using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoEditTeamRoleHpInfoItem : UIMonoBase
{
	public Transform transRoleHead;

	public Image imgBg;

	public UITextMeshPro txtPos;

	public Image imgRoleIcon;

	public Image imgFrame;

	public UITextMeshPro txtRoleNone;

	public UITextMeshPro txtRoleName;

	public UITextMeshPro txtHpNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transRoleHead = GetUIObjectByIndex<Transform>(0);
		imgBg = GetUIObjectByIndex<Image>(1);
		txtPos = GetUIObjectByIndex<UITextMeshPro>(2);
		imgRoleIcon = GetUIObjectByIndex<Image>(3);
		imgFrame = GetUIObjectByIndex<Image>(4);
		txtRoleNone = GetUIObjectByIndex<UITextMeshPro>(5);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(6);
		txtHpNum = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
