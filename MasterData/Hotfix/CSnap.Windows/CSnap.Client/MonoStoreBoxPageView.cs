using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreBoxPageView : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UISelectScrollView scrollList;

	public UISelectScrollView scrollRewardList;

	public GameObject goSkinKillDesc;

	public UITextMeshPro txtKillDesc;

	public Transform transSkinInfo;

	public Image imgSkinQuality;

	public UITextMeshPro txtSkinName;

	public UITextMeshPro txtSkinDes;

	public UIButton btnBuy;

	public UITextMeshPro txtEnter;

	public GameObject goSellOut;

	public Transform transComStorePriceItem;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public MonoSubpackageProgress SubpackageProgress;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		scrollList = GetUIObjectByIndex<UISelectScrollView>(1);
		scrollRewardList = GetUIObjectByIndex<UISelectScrollView>(2);
		goSkinKillDesc = GetUIObjectByIndex<Transform>(3).gameObject;
		txtKillDesc = GetUIObjectByIndex<UITextMeshPro>(4);
		transSkinInfo = GetUIObjectByIndex<Transform>(5);
		imgSkinQuality = GetUIObjectByIndex<Image>(6);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(7);
		txtSkinDes = GetUIObjectByIndex<UITextMeshPro>(8);
		btnBuy = GetUIObjectByIndex<UIButton>(9);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(10);
		goSellOut = GetUIObjectByIndex<Transform>(11).gameObject;
		transComStorePriceItem = GetUIObjectByIndex<Transform>(12);
		goProductDiscountItem = GetUIObjectByIndex<Transform>(19).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(20);
		SubpackageProgress = GetUIObjectByIndex<MonoSubpackageProgress>(21);
	}
}
