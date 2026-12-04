using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStorePurchasePriceBtnItem : UIMonoBase
{
	public UIButton btnUse;

	public UITextMeshPro txtEnter;

	public UIButton btnUseSpecial;

	public Image imgCurrency;

	public UITextMeshPro txtCurrencyNum;

	public UITextMeshPro txtOriginNum;

	public Image imgOriginNum;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnUse = GetUIObjectByIndex<UIButton>(0);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(1);
		btnUseSpecial = GetUIObjectByIndex<UIButton>(2);
		imgCurrency = GetUIObjectByIndex<Image>(3);
		txtCurrencyNum = GetUIObjectByIndex<UITextMeshPro>(4);
		txtOriginNum = GetUIObjectByIndex<UITextMeshPro>(5);
		imgOriginNum = GetUIObjectByIndex<Image>(6);
		goProductDiscountItem = GetUIObjectByIndex<Transform>(7).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(8);
	}
}
