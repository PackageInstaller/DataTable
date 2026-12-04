using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoItemDetailsPopupCommonPanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Image imgQualityLine;

	public GameObject goBtnDeco;

	public RawImage rawimgRawimgBox;

	public GameObject goItem;

	public Image imgQualityBg;

	public Image imgItem;

	public GameObject goDesc;

	public UITextMeshPro txtNumber;

	public UIButton btnGotoShow;

	public Image imgIcon;

	public UITextMeshPro txtItemName;

	public UIButton btnLock;

	public Image imgLock;

	public Transform ComReturnBtnItem;

	public Transform transItemDes;

	public UITextMeshPro txtItemDes;

	public Transform transItemDetailsSourceItem;

	public GameObject goItemList;

	public UIScrollView scrollChestItem;

	public GameObject goQuantitySelectorItem;

	public Transform QuantitySelectorItem;

	public GameObject goBtn;

	public UIButton btnUse;

	public UITextMeshPro txtEnter;

	public UITextMeshPro txtWorking;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		imgQualityLine = GetUIObjectByIndex<Image>(3);
		goBtnDeco = GetUIObjectByIndex<Transform>(4).gameObject;
		rawimgRawimgBox = GetUIObjectByIndex<RawImage>(5);
		goItem = GetUIObjectByIndex<Transform>(6).gameObject;
		imgQualityBg = GetUIObjectByIndex<Image>(7);
		imgItem = GetUIObjectByIndex<Image>(8);
		goDesc = GetUIObjectByIndex<Transform>(9).gameObject;
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(10);
		btnGotoShow = GetUIObjectByIndex<UIButton>(11);
		imgIcon = GetUIObjectByIndex<Image>(12);
		txtItemName = GetUIObjectByIndex<UITextMeshPro>(13);
		btnLock = GetUIObjectByIndex<UIButton>(14);
		imgLock = GetUIObjectByIndex<Image>(15);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(16);
		transItemDes = GetUIObjectByIndex<Transform>(17);
		txtItemDes = GetUIObjectByIndex<UITextMeshPro>(18);
		transItemDetailsSourceItem = GetUIObjectByIndex<Transform>(19);
		goItemList = GetUIObjectByIndex<Transform>(24).gameObject;
		scrollChestItem = GetUIObjectByIndex<UIScrollView>(25);
		goQuantitySelectorItem = GetUIObjectByIndex<Transform>(26).gameObject;
		QuantitySelectorItem = GetUIObjectByIndex<Transform>(27);
		goBtn = GetUIObjectByIndex<Transform>(33).gameObject;
		btnUse = GetUIObjectByIndex<UIButton>(34);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(35);
		txtWorking = GetUIObjectByIndex<UITextMeshPro>(36);
	}
}
