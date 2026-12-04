using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryOBAOAMainItem : UIMonoBase
{
	public Transform transBg;

	public Transform transTitle;

	public GameObject goAssetShowItem;

	public UIButton btnExchange;

	public Image imgDeco;

	public UITextMeshPro txtExchangeNum;

	public Transform transDownItem;

	public GameObject goProgress;

	public Image imgProgressBg;

	public Image imgFill;

	public UITextMeshPro txtTotalTicket;

	public Image imgTicket;

	public Transform uiListConsume;

	public UIButton btnReward;

	public Image imgRewardBg;

	public Image imgRewardBg2;

	public Image imgRewardIcon;

	public UIButton btnDesc;

	public UIToggleEx toggleSkip;

	public Transform transAnim;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transBg = GetUIObjectByIndex<Transform>(0);
		transTitle = GetUIObjectByIndex<Transform>(1);
		goAssetShowItem = GetUIObjectByIndex<Transform>(2).gameObject;
		btnExchange = GetUIObjectByIndex<UIButton>(9);
		imgDeco = GetUIObjectByIndex<Image>(10);
		txtExchangeNum = GetUIObjectByIndex<UITextMeshPro>(11);
		transDownItem = GetUIObjectByIndex<Transform>(12);
		goProgress = GetUIObjectByIndex<Transform>(21).gameObject;
		imgProgressBg = GetUIObjectByIndex<Image>(22);
		imgFill = GetUIObjectByIndex<Image>(23);
		txtTotalTicket = GetUIObjectByIndex<UITextMeshPro>(24);
		imgTicket = GetUIObjectByIndex<Image>(25);
		uiListConsume = GetUIObjectByIndex<Transform>(26);
		btnReward = GetUIObjectByIndex<UIButton>(33);
		imgRewardBg = GetUIObjectByIndex<Image>(34);
		imgRewardBg2 = GetUIObjectByIndex<Image>(35);
		imgRewardIcon = GetUIObjectByIndex<Image>(36);
		btnDesc = GetUIObjectByIndex<UIButton>(37);
		toggleSkip = GetUIObjectByIndex<UIToggleEx>(38);
		transAnim = GetUIObjectByIndex<Transform>(43);
	}
}
