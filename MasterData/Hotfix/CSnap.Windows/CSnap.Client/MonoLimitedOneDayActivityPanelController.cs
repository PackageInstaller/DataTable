using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLimitedOneDayActivityPanelController : UIMonoBase
{
	public Transform transGaussianBlur;

	public UIButton btnBg;

	public Image imgBackground05;

	public GameObject goContent;

	public UITextMeshPro txtContent;

	public Image imgBackground02;

	public Image imgBackground04;

	public Image imgBackground03;

	public Image imgTitleCN;

	public Image imgTitleEN;

	public UIButton btnClose;

	public UITextMeshPro txtTitleCN;

	public UITextMeshPro txtTitleEN;

	public UIButton btnHint;

	public Image imgIcon;

	public UITextMeshPro txtTime;

	public GameObject goRewardItemDay1;

	public GameObject goRewardItemDay2;

	public GameObject goRewardItemDay31;

	public GameObject goRewardItemDay32;

	public Image imgBackground06;

	public GameObject goBuy;

	public UIButton btnGoBuy;

	public UITextMeshPro txtGoBuy;

	public GameObject goBoxDiscount;

	public UITextMeshPro txtBoxDiscountRate;

	public UITextMeshPro txtOriginalPrice;

	public Image imgIconCoin;

	public UITextMeshPro txtDiscountPrice;

	public UIButton btnBought;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transGaussianBlur = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		imgBackground05 = GetUIObjectByIndex<Image>(2);
		goContent = GetUIObjectByIndex<Transform>(3).gameObject;
		txtContent = GetUIObjectByIndex<UITextMeshPro>(4);
		imgBackground02 = GetUIObjectByIndex<Image>(5);
		imgBackground04 = GetUIObjectByIndex<Image>(6);
		imgBackground03 = GetUIObjectByIndex<Image>(7);
		imgTitleCN = GetUIObjectByIndex<Image>(8);
		imgTitleEN = GetUIObjectByIndex<Image>(9);
		btnClose = GetUIObjectByIndex<UIButton>(10);
		txtTitleCN = GetUIObjectByIndex<UITextMeshPro>(11);
		txtTitleEN = GetUIObjectByIndex<UITextMeshPro>(12);
		btnHint = GetUIObjectByIndex<UIButton>(13);
		imgIcon = GetUIObjectByIndex<Image>(14);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(15);
		goRewardItemDay1 = GetUIObjectByIndex<Transform>(16).gameObject;
		goRewardItemDay2 = GetUIObjectByIndex<Transform>(37).gameObject;
		goRewardItemDay31 = GetUIObjectByIndex<Transform>(38).gameObject;
		goRewardItemDay32 = GetUIObjectByIndex<Transform>(39).gameObject;
		imgBackground06 = GetUIObjectByIndex<Image>(40);
		goBuy = GetUIObjectByIndex<Transform>(41).gameObject;
		btnGoBuy = GetUIObjectByIndex<UIButton>(42);
		txtGoBuy = GetUIObjectByIndex<UITextMeshPro>(43);
		goBoxDiscount = GetUIObjectByIndex<Transform>(44).gameObject;
		txtBoxDiscountRate = GetUIObjectByIndex<UITextMeshPro>(45);
		txtOriginalPrice = GetUIObjectByIndex<UITextMeshPro>(46);
		imgIconCoin = GetUIObjectByIndex<Image>(47);
		txtDiscountPrice = GetUIObjectByIndex<UITextMeshPro>(48);
		btnBought = GetUIObjectByIndex<UIButton>(49);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(50);
	}
}
