using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryBeachItem : UIMonoBase
{
	public Transform PatLightTail;

	public Transform transLotteryRewardItem1;

	public Transform transLotteryRewardItem2;

	public Transform transLotteryRewardItem3;

	public Transform transLotteryRewardItem4;

	public Transform transLotteryRewardItem5;

	public Transform transLotteryRewardItem6;

	public Transform transLotteryRewardItem7;

	public Transform transLotteryRewardItem8;

	public Transform transLotteryRewardItem9;

	public Transform transLotteryRewardItem10;

	public Transform AssetShowItem;

	public UIButton btnRewardPreView;

	public GameObject goGotoShow;

	public UITextMeshPro txtRewardName;

	public RawImage rawimgTitle;

	public UITextMeshPro txtTime;

	public UIButton btnReward;

	public UIButton btnDesc;

	public UIToggleEx toggleSkip;

	public Transform LotteryBeachConfirmItem;

	public UIButton btnReset;

	public UITextMeshPro txtEnter;

	public UIButton btnUnable;

	public override void RegisterUI()
	{
		base.RegisterUI();
		PatLightTail = GetUIObjectByIndex<Transform>(0);
		transLotteryRewardItem1 = GetUIObjectByIndex<Transform>(1);
		transLotteryRewardItem2 = GetUIObjectByIndex<Transform>(9);
		transLotteryRewardItem3 = GetUIObjectByIndex<Transform>(10);
		transLotteryRewardItem4 = GetUIObjectByIndex<Transform>(11);
		transLotteryRewardItem5 = GetUIObjectByIndex<Transform>(12);
		transLotteryRewardItem6 = GetUIObjectByIndex<Transform>(13);
		transLotteryRewardItem7 = GetUIObjectByIndex<Transform>(14);
		transLotteryRewardItem8 = GetUIObjectByIndex<Transform>(15);
		transLotteryRewardItem9 = GetUIObjectByIndex<Transform>(16);
		transLotteryRewardItem10 = GetUIObjectByIndex<Transform>(17);
		AssetShowItem = GetUIObjectByIndex<Transform>(18);
		btnRewardPreView = GetUIObjectByIndex<UIButton>(19);
		goGotoShow = GetUIObjectByIndex<Transform>(20).gameObject;
		txtRewardName = GetUIObjectByIndex<UITextMeshPro>(21);
		rawimgTitle = GetUIObjectByIndex<RawImage>(22);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(23);
		btnReward = GetUIObjectByIndex<UIButton>(24);
		btnDesc = GetUIObjectByIndex<UIButton>(25);
		toggleSkip = GetUIObjectByIndex<UIToggleEx>(26);
		LotteryBeachConfirmItem = GetUIObjectByIndex<Transform>(27);
		btnReset = GetUIObjectByIndex<UIButton>(33);
		txtEnter = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "grp_Content/grp_RightBottom/grp_Draw/#btn_Reset/Root/#txt_Enter");
		btnUnable = GetUIObjectByIndex<UIButton>(34);
	}
}
