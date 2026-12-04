using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStorePackView : UIMonoBase
{
	public Transform transExpand;

	public UIButton btnFold;

	public Transform transFold;

	public UIButton btnExpand;

	public UISelectScrollView scrollList;

	public UIButton btnBuySingle;

	public GameObject goSingleCost;

	public Image imgIcon01;

	public UITextMeshPro txtSingleCost;

	public UITextMeshPro txtSingle;

	public UITextMeshPro txtGrey;

	public GameObject goSave;

	public UITextMeshPro txtSave;

	public UIButton btnBuy;

	public Image imgIcon02;

	public UITextMeshPro txtBuyCost;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public Transform transComStorePriceItem;

	public UITextMeshPro txtBuy;

	public GameObject goSellOut;

	public UITextMeshPro txtEnter;

	public GameObject goPreview;

	public UISelectScrollView scrollRewardList;

	public Transform transSkinInfo;

	public UIButton btnGotoShow;

	public Image imgIcon;

	public UITextMeshPro txtRoleName;

	public Image imgSkinQuality;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtSubTiltle;

	public Transform AssetShowItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transExpand = GetUIObjectByIndex<Transform>(0);
		btnFold = GetUIObjectByIndex<UIButton>(1);
		transFold = GetUIObjectByIndex<Transform>(2);
		btnExpand = GetUIObjectByIndex<UIButton>(3);
		scrollList = GetUIObjectByIndex<UISelectScrollView>(4);
		btnBuySingle = GetUIObjectByIndex<UIButton>(5);
		goSingleCost = GetUIObjectByIndex<Transform>(6).gameObject;
		imgIcon01 = GetUIObjectByIndex<Image>(7);
		txtSingleCost = GetUIObjectByIndex<UITextMeshPro>(8);
		txtSingle = GetUIObjectByIndex<UITextMeshPro>(9);
		txtGrey = GetUIObjectByIndex<UITextMeshPro>(10);
		goSave = GetUIObjectByIndex<Transform>(11).gameObject;
		txtSave = GetUIObjectByIndex<UITextMeshPro>(12);
		btnBuy = GetUIObjectByIndex<UIButton>(13);
		imgIcon02 = GetUIObjectByIndex<Image>(14);
		txtBuyCost = GetUIObjectByIndex<UITextMeshPro>(15);
		goProductDiscountItem = GetUIObjectByIndex<Transform>(16).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(17);
		transComStorePriceItem = GetUIObjectByIndex<Transform>(18);
		txtBuy = GetUIObjectByIndex<UITextMeshPro>(25);
		goSellOut = GetUIObjectByIndex<Transform>(26).gameObject;
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(27);
		goPreview = GetUIObjectByIndex<Transform>(28).gameObject;
		scrollRewardList = GetUIObjectByIndex<UISelectScrollView>(29);
		transSkinInfo = GetUIObjectByIndex<Transform>(30);
		btnGotoShow = GetUIObjectByIndex<UIButton>(31);
		imgIcon = GetUIObjectByIndex<Image>(32);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(33);
		imgSkinQuality = GetUIObjectByIndex<Image>(34);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(35);
		txtSubTiltle = GetUIObjectByIndex<UITextMeshPro>(36);
		AssetShowItem = GetUIObjectByIndex<Transform>(37);
	}
}
