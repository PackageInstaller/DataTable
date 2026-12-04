using UnityEngine;

namespace CSnap.Client;

public class MonoBPPurchaseWindowController : UIMonoBase
{
	public Transform BPLeftPreviewRewardItem;

	public GameObject goHighInfo;

	public GameObject goRewardNml;

	public UIScrollView scrollHighReward;

	public GameObject goRewardHigh;

	public UIScrollView scrollUpHighReward;

	public GameObject goEmptyHigh;

	public UITextMeshPro txtEmptyHigh;

	public UIButton btnBuyHigh;

	public Transform transHighStorePrice;

	public GameObject goHighProductDiscount;

	public UITextMeshPro txtDiscount;

	public UIButton btnHighGrey;

	public UITextMeshPro txtEnter;

	public GameObject goDeluxeInfo;

	public GameObject goReward;

	public GameObject goDeluxeLv;

	public UITextMeshPro txtDeluxeLv;

	public UIScrollView scrollDeluxeReward;

	public GameObject goRewardDeluxe;

	public UIScrollView scrollUpDeluxeReward;

	public GameObject goEmptyDeluxe;

	public UITextMeshPro txtEmptyDeluxe;

	public UIButton btnBuyDeluxe;

	public Transform DeluxePriceShow;

	public GameObject goDeluxeProductDiscount;

	public UITextMeshPro txtDeluxeDiscount;

	public UIButton btnDeluxeGrey;

	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		BPLeftPreviewRewardItem = GetUIObjectByIndex<Transform>(0);
		goHighInfo = GetUIObjectByIndex<Transform>(20).gameObject;
		goRewardNml = GetUIObjectByIndex<Transform>(21).gameObject;
		scrollHighReward = GetUIObjectByIndex<UIScrollView>(22);
		goRewardHigh = GetUIObjectByIndex<Transform>(23).gameObject;
		scrollUpHighReward = GetUIObjectByIndex<UIScrollView>(24);
		goEmptyHigh = GetUIObjectByIndex<Transform>(25).gameObject;
		txtEmptyHigh = GetUIObjectByIndex<UITextMeshPro>(26);
		btnBuyHigh = GetUIObjectByIndex<UIButton>(27);
		transHighStorePrice = GetUIObjectByIndex<Transform>(28);
		goHighProductDiscount = GetUIObjectByIndex<Transform>(35).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(36);
		btnHighGrey = GetUIObjectByIndex<UIButton>(37);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(38);
		goDeluxeInfo = GetUIObjectByIndex<Transform>(39).gameObject;
		goReward = GetUIObjectByIndex<Transform>(40).gameObject;
		goDeluxeLv = GetUIObjectByIndex<Transform>(41).gameObject;
		txtDeluxeLv = GetUIObjectByIndex<UITextMeshPro>(42);
		scrollDeluxeReward = GetUIObjectByIndex<UIScrollView>(43);
		goRewardDeluxe = GetUIObjectByIndex<Transform>(44).gameObject;
		scrollUpDeluxeReward = GetUIObjectByIndex<UIScrollView>(45);
		goEmptyDeluxe = GetUIObjectByIndex<Transform>(46).gameObject;
		txtEmptyDeluxe = GetUIObjectByIndex<UITextMeshPro>(47);
		btnBuyDeluxe = GetUIObjectByIndex<UIButton>(48);
		DeluxePriceShow = GetUIObjectByIndex<Transform>(49);
		goDeluxeProductDiscount = GetUIObjectByIndex<Transform>(50).gameObject;
		txtDeluxeDiscount = GetUIObjectByIndex<UITextMeshPro>(51);
		btnDeluxeGrey = GetUIObjectByIndex<UIButton>(52);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(53);
	}
}
