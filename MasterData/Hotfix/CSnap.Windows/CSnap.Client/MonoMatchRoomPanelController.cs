using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMatchRoomPanelController : UIMonoBase
{
	public GameObject goHideOnLobby;

	public ComTitleBar ComTitleBar;

	public Transform threeMode;

	public Transform contentPosThree1;

	public Transform contentPosThree2;

	public Transform contentPosThree3;

	public Transform fiveMode;

	public Transform contentPosFive1;

	public Transform contentPosFive2;

	public Transform contentPosFive3;

	public Transform contentPosFive4;

	public Transform contentPosFive5;

	public Transform transRoleItems;

	public Transform transRoomEditTeamItem;

	public GameObject goBtnGroupTop;

	public UIButton btnReplace;

	public UIButton btnQuit;

	public GameObject goWaitTime;

	public UITextMeshPro txtTime;

	public UIButton btnReady;

	public Image imgPVEOutCircle;

	public Image imgPVECircleProgress;

	public Image imgPVEDownloadIcon;

	public Image imgPVEPauseIcon;

	public UIButton btnCancelReady;

	public UIButton btnStart;

	public UIButton btnStartDisable;

	public UIButton btnCancelMatch;

	public UIList_New listMsg;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goHideOnLobby = GetUIObjectByIndex<Transform>(0).gameObject;
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(1);
		threeMode = GetUIObjectByIndex<Transform>(12);
		contentPosThree1 = GetUIObjectByIndex<Transform>(13);
		contentPosThree2 = GetUIObjectByIndex<Transform>(14);
		contentPosThree3 = GetUIObjectByIndex<Transform>(15);
		fiveMode = GetUIObjectByIndex<Transform>(16);
		contentPosFive1 = GetUIObjectByIndex<Transform>(17);
		contentPosFive2 = GetUIObjectByIndex<Transform>(18);
		contentPosFive3 = GetUIObjectByIndex<Transform>(19);
		contentPosFive4 = GetUIObjectByIndex<Transform>(20);
		contentPosFive5 = GetUIObjectByIndex<Transform>(21);
		transRoleItems = GetUIObjectByIndex<Transform>(22);
		transRoomEditTeamItem = GetUIObjectByIndex<Transform>(23);
		goBtnGroupTop = GetUIObjectByIndex<Transform>(36).gameObject;
		btnReplace = GetUIObjectByIndex<UIButton>(37);
		btnQuit = GetUIObjectByIndex<UIButton>(38);
		goWaitTime = GetUIObjectByIndex<Transform>(39).gameObject;
		txtTime = GetUIObjectByIndex<UITextMeshPro>(40);
		btnReady = GetUIObjectByIndex<UIButton>(41);
		imgPVEOutCircle = GetUIObjectByIndex<Image>(42);
		imgPVECircleProgress = GetUIObjectByIndex<Image>(43);
		imgPVEDownloadIcon = GetUIObjectByIndex<Image>(44);
		imgPVEPauseIcon = GetUIObjectByIndex<Image>(45);
		btnCancelReady = GetUIObjectByIndex<UIButton>(46);
		btnStart = GetUIObjectByIndex<UIButton>(47);
		btnStartDisable = GetUIObjectByIndex<UIButton>(48);
		btnCancelMatch = GetUIObjectByIndex<UIButton>(49);
		listMsg = GetUIObjectByIndex<UIList_New>(50);
	}
}
