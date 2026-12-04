using UnityEngine;

namespace CSnap.Client;

public class MonoLaunchActivitySignWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public UIButton btnInfo;

	public UITextMeshPro txtTime;

	public Transform rawimageShow;

	public UITextMeshPro txtName;

	public UITextMeshPro txtReward;

	public UIButton btnRewardCheck;

	public UIScrollView scrollItem;

	public Transform LaunchActivitySignSpecialItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
		btnInfo = GetUIObjectByIndex<UIButton>(11);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(12);
		rawimageShow = GetUIObjectByIndex<Transform>(13);
		txtName = GetUIObjectByIndex<UITextMeshPro>(14);
		txtReward = GetUIObjectByIndex<UITextMeshPro>(15);
		btnRewardCheck = GetUIObjectByIndex<UIButton>(16);
		scrollItem = GetUIObjectByIndex<UIScrollView>(17);
		LaunchActivitySignSpecialItem = GetUIObjectByIndex<Transform>(18);
	}
}
