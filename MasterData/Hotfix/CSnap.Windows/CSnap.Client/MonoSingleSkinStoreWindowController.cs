using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSingleSkinStoreWindowController : UIMonoBase
{
	public Transform AssetShowItem;

	public Transform transSkinInfo;

	public UIButton btnGotoShow;

	public Image imgIcon;

	public GameObject goSkinKillDesc;

	public UITextMeshPro txtSkinKillDes;

	public UITextMeshPro txtSkinName;

	public GameObject goRoleName;

	public UITextMeshPro txtRoleName;

	public GameObject goSkinDesc;

	public UITextMeshPro txtSkinDes;

	public ComTitleBar ComTitleBar;

	public GameObject goNotArrivedBtn;

	public UIButton btnNotArrived;

	public UITextMeshPro txtNotArrived;

	public UIList_New listPriceBtn;

	public GameObject goSellOut;

	public UITextMeshPro txtEnter;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public override void RegisterUI()
	{
		base.RegisterUI();
		AssetShowItem = GetUIObjectByIndex<Transform>(0);
		transSkinInfo = GetUIObjectByIndex<Transform>(7);
		btnGotoShow = GetUIObjectByIndex<UIButton>(8);
		imgIcon = GetUIObjectByIndex<Image>(9);
		goSkinKillDesc = GetUIObjectByIndex<Transform>(10).gameObject;
		txtSkinKillDes = GetUIObjectByIndex<UITextMeshPro>(11);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(12);
		goRoleName = GetUIObjectByIndex<Transform>(13).gameObject;
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(14);
		goSkinDesc = GetUIObjectByIndex<Transform>(15).gameObject;
		txtSkinDes = GetUIObjectByIndex<UITextMeshPro>(16);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(17);
		goNotArrivedBtn = GetUIObjectByIndex<Transform>(28).gameObject;
		btnNotArrived = GetUIObjectByIndex<UIButton>(29);
		txtNotArrived = GetUIObjectByIndex<UITextMeshPro>(30);
		listPriceBtn = GetUIObjectByIndex<UIList_New>(31);
		goSellOut = GetUIObjectByIndex<Transform>(41).gameObject;
		txtEnter = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Down/#go_SellOut/Root/#txt_Enter");
		goProductDiscountItem = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/#go_ProductDiscountItem").gameObject;
		txtDiscount = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/#go_ProductDiscountItem/#txt_discount");
	}
}
