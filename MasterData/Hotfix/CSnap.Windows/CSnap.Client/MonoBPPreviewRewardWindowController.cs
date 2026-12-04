using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBPPreviewRewardWindowController : UIMonoBase
{
	public UITextMeshPro txtRewardDesc;

	public Image imgQuality;

	public GameObject goRoleName;

	public UITextMeshPro txtRewardName;

	public UITextMeshPro txtDes;

	public UIButton btnGotoShow;

	public UITextMeshPro txtDesc;

	public UIScrollView scrollPremiumItem;

	public UIScrollView scrollDeluxeItem;

	public UIButton btnBuyDeluxe;

	public UITextMeshPro txtDeluxeBtn;

	public Transform transDeluxeStorePrice;

	public Transform transProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public ComTitleBar ComTitleBar;

	public Transform AssetShowItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtRewardDesc = GetUIObjectByIndex<UITextMeshPro>(0);
		imgQuality = GetUIObjectByIndex<Image>(1);
		goRoleName = GetUIObjectByIndex<Transform>(2).gameObject;
		txtRewardName = GetUIObjectByIndex<UITextMeshPro>(3);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(4);
		btnGotoShow = GetUIObjectByIndex<UIButton>(5);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(6);
		scrollPremiumItem = GetUIObjectByIndex<UIScrollView>(7);
		scrollDeluxeItem = GetUIObjectByIndex<UIScrollView>(8);
		btnBuyDeluxe = GetUIObjectByIndex<UIButton>(9);
		txtDeluxeBtn = GetUIObjectByIndex<UITextMeshPro>(10);
		transDeluxeStorePrice = GetUIObjectByIndex<Transform>(11);
		transProductDiscountItem = GetUIObjectByIndex<Transform>(18);
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(19);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(20);
		AssetShowItem = GetUIObjectByIndex<Transform>(31);
	}
}
