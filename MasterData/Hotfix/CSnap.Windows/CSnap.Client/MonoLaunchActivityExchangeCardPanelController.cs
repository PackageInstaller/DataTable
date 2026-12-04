using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLaunchActivityExchangeCardPanelController : UIMonoBase
{
	public Transform SimpleReturnBgBtnItem;

	public Transform Root;

	public Image imgQualityLine;

	public RawImage rawimgRawimgBox;

	public UITextMeshPro txtPackNum;

	public UITextMeshPro txtOwner;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UITextMeshPro txtItemDes;

	public UIScrollView scrollChestItem;

	public UIButton btnGetMoore;

	public UITextMeshPro txtMore;

	public UIButton btnPurchase;

	public UITextMeshPro txtUse;

	public override void RegisterUI()
	{
		base.RegisterUI();
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(0);
		Root = GetUIObjectByIndex<Transform>(1);
		imgQualityLine = GetUIObjectByIndex<Image>(2);
		rawimgRawimgBox = GetUIObjectByIndex<RawImage>(3);
		txtPackNum = GetUIObjectByIndex<UITextMeshPro>(4);
		txtOwner = GetUIObjectByIndex<UITextMeshPro>(5);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(6);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(7);
		txtItemDes = GetUIObjectByIndex<UITextMeshPro>(8);
		scrollChestItem = GetUIObjectByIndex<UIScrollView>(9);
		btnGetMoore = GetUIObjectByIndex<UIButton>(10);
		txtMore = GetUIObjectByIndex<UITextMeshPro>(11);
		btnPurchase = GetUIObjectByIndex<UIButton>(12);
		txtUse = GetUIObjectByIndex<UITextMeshPro>(13);
	}
}
