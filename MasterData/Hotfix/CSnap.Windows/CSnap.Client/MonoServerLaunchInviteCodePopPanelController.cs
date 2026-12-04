using UnityEngine;

namespace CSnap.Client;

public class MonoServerLaunchInviteCodePopPanelController : UIMonoBase
{
	public Transform Root;

	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public GameObject goInputCode;

	public Transform ComInputItem;

	public GameObject goBindPlayer;

	public Transform UserHeadItemView;

	public UITextMeshPro txtPlayerName;

	public Transform transTitle;

	public UIButton btnCancel;

	public UITextMeshPro txtEnter;

	public UIButton btnConfirm;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		goInputCode = GetUIObjectByIndex<Transform>(3).gameObject;
		ComInputItem = GetUIObjectByIndex<Transform>(4);
		goBindPlayer = GetUIObjectByIndex<Transform>(5).gameObject;
		UserHeadItemView = GetUIObjectByIndex<Transform>(6);
		txtPlayerName = GetUIObjectByIndex<UITextMeshPro>(7);
		transTitle = GetUIObjectByIndex<Transform>(8);
		btnCancel = GetUIObjectByIndex<UIButton>(11);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(12);
		btnConfirm = GetUIObjectByIndex<UIButton>(13);
	}
}
