using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreSkinSetView : UIMonoBase
{
	public UISelectScrollView scrollList;

	public Transform AssetShowItem;

	public GameObject goPreview;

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

	public UISelectScrollView scrollRewardList;

	public Transform transSkinInfo;

	public GameObject goSkinQuality;

	public UIButton btnGotoShow;

	public Image imgIcon;

	public UITextMeshPro txtRoleName;

	public Image imgSkinQuality;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtSubTiltle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollList = GetUIObjectByIndex<UISelectScrollView>(0);
		AssetShowItem = GetUIObjectByIndex<Transform>(1);
		goPreview = GetUIObjectByIndex<Transform>(8).gameObject;
		btnBuySingle = GetUIObjectByIndex<UIButton>(9);
		goSingleCost = GetUIObjectByIndex<Transform>(10).gameObject;
		imgIcon01 = GetUIObjectByIndex<Image>(11);
		txtSingleCost = GetUIObjectByIndex<UITextMeshPro>(12);
		txtSingle = GetUIObjectByIndex<UITextMeshPro>(13);
		txtGrey = GetUIObjectByIndex<UITextMeshPro>(14);
		goSave = GetUIObjectByIndex<Transform>(15).gameObject;
		txtSave = GetUIObjectByIndex<UITextMeshPro>(16);
		btnBuy = GetUIObjectByIndex<UIButton>(17);
		imgIcon02 = GetUIObjectByIndex<Image>(18);
		txtBuyCost = GetUIObjectByIndex<UITextMeshPro>(19);
		goProductDiscountItem = GetUIObjectByIndex<Transform>(20).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(21);
		transComStorePriceItem = GetUIObjectByIndex<Transform>(22);
		txtBuy = GetUIObjectByIndex<UITextMeshPro>(29);
		goSellOut = GetUIObjectByIndex<Transform>(30).gameObject;
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(31);
		scrollRewardList = GetUIObjectByIndex<UISelectScrollView>(32);
		transSkinInfo = GetUIObjectByIndex<Transform>(33);
		goSkinQuality = GetUIObjectByIndex<Transform>(34).gameObject;
		btnGotoShow = GetUIObjectByIndex<UIButton>(35);
		imgIcon = GetUIObjectByIndex<Image>(36);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(37);
		imgSkinQuality = GetUIObjectByIndex<Image>(38);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(39);
		txtSubTiltle = GetUIObjectByIndex<UITextMeshPro>(40);
	}
}
