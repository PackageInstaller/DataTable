using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreLotteryView : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtTime;

	public UIButton btnHint;

	public Image imgIcon;

	public UIButton btnGotoShop;

	public UITextMeshPro txtExchangeNum;

	public UISelectScrollView scrollList;

	public Transform AssetShowItem;

	public UIButton btnRewardPreview;

	public UISelectScrollView scrollRewardList;

	public Transform transSkinInfo;

	public GameObject goGoToShow;

	public UIButton btnGotoShow;

	public UITextMeshPro txtSkinBeLong;

	public UITextMeshPro txtRoleName;

	public Image imgSkinQuality;

	public UITextMeshPro txtSkinName;

	public UIButton btnDrawOne;

	public Image imgCostIconOne;

	public UITextMeshPro txtCostOnce;

	public UITextMeshPro txtOnce;

	public UIButton btnDrawMore;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public GameObject goOriginal;

	public UITextMeshPro txtOriginalPrice;

	public Image imgCostIcon;

	public UITextMeshPro txtCostTen;

	public UITextMeshPro txtTen;

	public GameObject goSellOut;

	public UITextMeshPro txtEnter;

	public UITextMeshPro txtTips;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
		btnHint = GetUIObjectByIndex<UIButton>(2);
		imgIcon = GetUIObjectByIndex<Image>(3);
		btnGotoShop = GetUIObjectByIndex<UIButton>(4);
		txtExchangeNum = GetUIObjectByIndex<UITextMeshPro>(5);
		scrollList = GetUIObjectByIndex<UISelectScrollView>(6);
		AssetShowItem = GetUIObjectByIndex<Transform>(7);
		btnRewardPreview = GetUIObjectByIndex<UIButton>(14);
		scrollRewardList = GetUIObjectByIndex<UISelectScrollView>(15);
		transSkinInfo = GetUIObjectByIndex<Transform>(16);
		goGoToShow = GetUIObjectByIndex<Transform>(17).gameObject;
		btnGotoShow = GetUIObjectByIndex<UIButton>(18);
		txtSkinBeLong = GetUIObjectByIndex<UITextMeshPro>(19);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(20);
		imgSkinQuality = GetUIObjectByIndex<Image>(21);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(22);
		btnDrawOne = GetUIObjectByIndex<UIButton>(23);
		imgCostIconOne = GetUIObjectByIndex<Image>(24);
		txtCostOnce = GetUIObjectByIndex<UITextMeshPro>(25);
		txtOnce = GetUIObjectByIndex<UITextMeshPro>(26);
		btnDrawMore = GetUIObjectByIndex<UIButton>(27);
		goProductDiscountItem = GetUIObjectByIndex<Transform>(28).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(29);
		goOriginal = GetUIObjectByIndex<Transform>(30).gameObject;
		txtOriginalPrice = GetUIObjectByIndex<UITextMeshPro>(31);
		imgCostIcon = GetUIObjectByIndex<Image>(32);
		txtCostTen = GetUIObjectByIndex<UITextMeshPro>(33);
		txtTen = GetUIObjectByIndex<UITextMeshPro>(34);
		goSellOut = GetUIObjectByIndex<Transform>(35).gameObject;
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(36);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(37);
	}
}
