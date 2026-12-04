using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryNightItem : UIMonoBase
{
	public GameObject goAssetShowItem;

	public UITextMeshPro txtTime;

	public Transform transReward01;

	public Transform transReward02;

	public Transform transReward03;

	public Transform transReward04;

	public Transform transReward05;

	public Transform transReward06;

	public UIButton btnRewardPreView;

	public GameObject goGotoShow;

	public UITextMeshPro txtRewardName;

	public Transform transTitle;

	public GameObject goSupertesttitle;

	public UIButton btnProgress;

	public UITextMeshPro txtProgress;

	public UIButton btnDetail;

	public UIButton btnExplain;

	public UIToggleEx toggleSkip;

	public UIButton btnPurchase;

	public UITextMeshPro txtEnter;

	public GameObject goConsume;

	public Image imgIcon;

	public UITextMeshPro txtConsume;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goAssetShowItem = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTime = GetUIObjectByIndex<UITextMeshPro>(6);
		transReward01 = GetUIObjectByIndex<Transform>(7);
		transReward02 = GetUIObjectByIndex<Transform>(8);
		transReward03 = GetUIObjectByIndex<Transform>(9);
		transReward04 = GetUIObjectByIndex<Transform>(10);
		transReward05 = GetUIObjectByIndex<Transform>(11);
		transReward06 = GetUIObjectByIndex<Transform>(12);
		btnRewardPreView = GetUIObjectByIndex<UIButton>(13);
		goGotoShow = GetUIObjectByIndex<Transform>(14).gameObject;
		txtRewardName = GetUIObjectByIndex<UITextMeshPro>(15);
		transTitle = GetUIObjectByIndex<Transform>(16);
		goSupertesttitle = GetUIObjectByIndex<Transform>(17).gameObject;
		btnProgress = GetUIObjectByIndex<UIButton>(20);
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(21);
		btnDetail = GetUIObjectByIndex<UIButton>(22);
		btnExplain = GetUIObjectByIndex<UIButton>(23);
		toggleSkip = GetUIObjectByIndex<UIToggleEx>(24);
		btnPurchase = GetUIObjectByIndex<UIButton>(25);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(26);
		goConsume = GetUIObjectByIndex<Transform>(27).gameObject;
		imgIcon = GetUIObjectByIndex<Image>(28);
		txtConsume = GetUIObjectByIndex<UITextMeshPro>(29);
	}
}
