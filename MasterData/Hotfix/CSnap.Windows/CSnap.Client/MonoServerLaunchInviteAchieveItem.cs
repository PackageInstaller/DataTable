using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoServerLaunchInviteAchieveItem : UIMonoBase
{
	public Transform transPlayerHead;

	public UITextMeshPro txtPlayerName;

	public UITextMeshPro txtPlayerState;

	public Transform ComUserTitleItem;

	public UITextMeshPro txtTask01;

	public Image imgTaskDone01;

	public UITextMeshPro txtTask02;

	public Image imgTaskDone02;

	public UIButton btnApply;

	public UIButton btnInvite;

	public UIButton btnChat;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transPlayerHead = GetUIObjectByIndex<Transform>(0);
		txtPlayerName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtPlayerState = GetUIObjectByIndex<UITextMeshPro>(2);
		ComUserTitleItem = GetUIObjectByIndex<Transform>(3);
		txtTask01 = GetUIObjectByIndex<UITextMeshPro>(7);
		imgTaskDone01 = GetUIObjectByIndex<Image>(8);
		txtTask02 = GetUIObjectByIndex<UITextMeshPro>(9);
		imgTaskDone02 = GetUIObjectByIndex<Image>(10);
		btnApply = GetUIObjectByIndex<UIButton>(11);
		btnInvite = GetUIObjectByIndex<UIButton>(12);
		btnChat = GetUIObjectByIndex<UIButton>(13);
	}
}
