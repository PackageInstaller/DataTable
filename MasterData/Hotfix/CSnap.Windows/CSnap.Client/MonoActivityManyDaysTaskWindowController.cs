using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityManyDaysTaskWindowController : UIMonoBase
{
	public RawImage rawimgRewardShow;

	public UIButton btnRewardShow;

	public Transform imgGun;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtTitle;

	public UIList_New listTaskGroup;

	public GameObject goFixedTask;

	public Image imgTaskBar2;

	public UITextMeshPro txtFixedTaskProgress;

	public UITextMeshPro txtFixedTaskDes;

	public UIButton btnTaskHint;

	public Transform transFixedComItem;

	public GameObject goNotReach;

	public UIButton btnReceive;

	public UITextMeshPro txtEnter;

	public GameObject goReceived;

	public GameObject goLock;

	public Image imgIconLock;

	public UITextMeshPro txtLockTime;

	public UIScrollView scrollTaskList;

	public Transform transManyDaysTaskAccumItem;

	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgRewardShow = GetUIObjectByIndex<RawImage>(0);
		btnRewardShow = GetUIObjectByIndex<UIButton>(1);
		imgGun = GetUIObjectByIndex<Transform>(2);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(3);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(4);
		listTaskGroup = GetUIObjectByIndex<UIList_New>(5);
		goFixedTask = GetUIObjectByIndex<Transform>(13).gameObject;
		imgTaskBar2 = GetUIObjectByIndex<Image>(14);
		txtFixedTaskProgress = GetUIObjectByIndex<UITextMeshPro>(15);
		txtFixedTaskDes = GetUIObjectByIndex<UITextMeshPro>(16);
		btnTaskHint = GetUIObjectByIndex<UIButton>(17);
		transFixedComItem = GetUIObjectByIndex<Transform>(18);
		goNotReach = GetUIObjectByIndex<Transform>(35).gameObject;
		btnReceive = GetUIObjectByIndex<UIButton>(36);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(37);
		goReceived = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/grp_Content/grp_Right/grp_Task/grp_Task2/#go_FixedTask/grp_State/#go_Received").gameObject;
		goLock = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/grp_Content/grp_Right/grp_Task/grp_Task2/#go_FixedTask/#go_Lock").gameObject;
		imgIconLock = GetUIObjectByIndex<Image>(38);
		txtLockTime = GetUIObjectByIndex<UITextMeshPro>(39);
		scrollTaskList = GetUIObjectByIndex<UIScrollView>(40);
		transManyDaysTaskAccumItem = GetUIObjectByIndex<Transform>(41);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(54);
	}
}
