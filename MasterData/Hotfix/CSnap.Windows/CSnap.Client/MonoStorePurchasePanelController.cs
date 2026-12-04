using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStorePurchasePanelController : UIMonoBase
{
	public Transform SimpleReturnBgBtnItem;

	public Transform Root;

	public Transform transResource;

	public Image imgQualityLine;

	public GameObject goBtnDeco;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public GameObject goTimeTag;

	public GameObject goTag;

	public Image imgTimeTag;

	public UITextMeshPro txtTimeTag;

	public UITextMeshPro txtOwner;

	public GameObject goNum;

	public UITextMeshPro txtPackNum;

	public RawImage rawimgRawimgBox;

	public Image imgItem;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtItemName;

	public Transform ComReturnBtnItem;

	public UITextMeshPro txtItemDes;

	public GameObject goItemList;

	public UIScrollView scrollChestItem;

	public GameObject goQuantitySelectorItem;

	public Transform QuantitySelectorItem;

	public GameObject goNotArrivedBtn;

	public UIButton btnNotArrived;

	public UITextMeshPro txtEnter;

	public UIList_New listPriceBtn;

	public override void RegisterUI()
	{
		base.RegisterUI();
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(0);
		Root = GetUIObjectByIndex<Transform>(1);
		transResource = GetUIObjectByIndex<Transform>(2);
		imgQualityLine = GetUIObjectByIndex<Image>(6);
		goBtnDeco = GetUIObjectByIndex<Transform>(7).gameObject;
		goProductDiscountItem = GetUIObjectByIndex<Transform>(8).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(9);
		goTimeTag = GetUIObjectByIndex<Transform>(10).gameObject;
		goTag = GetUIObjectByIndex<Transform>(11).gameObject;
		imgTimeTag = GetUIObjectByIndex<Image>(12);
		txtTimeTag = GetUIObjectByIndex<UITextMeshPro>(13);
		txtOwner = GetUIObjectByIndex<UITextMeshPro>(14);
		goNum = GetUIObjectByIndex<Transform>(15).gameObject;
		txtPackNum = GetUIObjectByIndex<UITextMeshPro>(16);
		rawimgRawimgBox = GetUIObjectByIndex<RawImage>(17);
		imgItem = GetUIObjectByIndex<Image>(18);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(19);
		txtItemName = GetUIObjectByIndex<UITextMeshPro>(20);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(21);
		txtItemDes = GetUIObjectByIndex<UITextMeshPro>(22);
		goItemList = GetUIObjectByIndex<Transform>(23).gameObject;
		scrollChestItem = GetUIObjectByIndex<UIScrollView>(24);
		goQuantitySelectorItem = GetUIObjectByIndex<Transform>(25).gameObject;
		QuantitySelectorItem = GetUIObjectByIndex<Transform>(26);
		goNotArrivedBtn = GetUIObjectByIndex<Transform>(31).gameObject;
		btnNotArrived = GetUIObjectByIndex<UIButton>(32);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(33);
		listPriceBtn = GetUIObjectByIndex<UIList_New>(34);
	}
}
