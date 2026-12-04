using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLimitedBPPanelController : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtTime;

	public UIButton btnHint;

	public UIList_New listTaskGroup;

	public GameObject goDesc;

	public UIButton btnRegularHint;

	public UIButton btnPremiumHint;

	public GameObject goTask;

	public UIScrollView scrollTaskListCont;

	public GameObject goReward;

	public UIScrollView scrollRewardListCont;

	public GameObject goButtom;

	public UIButton btnBuy;

	public Image imgIcon02;

	public UITextMeshPro txtBuyCost;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public Transform transComStorePriceItem;

	public UITextMeshPro txtBuy;

	public GameObject goFxB;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(18);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(19);
		btnHint = GetUIObjectByIndex<UIButton>(20);
		listTaskGroup = GetUIObjectByIndex<UIList_New>(21);
		goDesc = GetUIObjectByIndex<Transform>(25).gameObject;
		btnRegularHint = GetUIObjectByIndex<UIButton>(26);
		btnPremiumHint = GetUIObjectByIndex<UIButton>(27);
		goTask = GetUIObjectByIndex<Transform>(28).gameObject;
		scrollTaskListCont = GetUIObjectByIndex<UIScrollView>(29);
		goReward = GetUIObjectByIndex<Transform>(30).gameObject;
		scrollRewardListCont = GetUIObjectByIndex<UIScrollView>(31);
		goButtom = GetUIObjectByIndex<Transform>(32).gameObject;
		btnBuy = GetUIObjectByIndex<UIButton>(33);
		imgIcon02 = GetUIObjectByIndex<Image>(34);
		txtBuyCost = GetUIObjectByIndex<UITextMeshPro>(35);
		goProductDiscountItem = GetUIObjectByIndex<Transform>(36).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(37);
		transComStorePriceItem = GetUIObjectByIndex<Transform>(38);
		txtBuy = GetUIObjectByIndex<UITextMeshPro>(44);
		goFxB = GetUIObjectByIndex<Transform>(45).gameObject;
	}
}
