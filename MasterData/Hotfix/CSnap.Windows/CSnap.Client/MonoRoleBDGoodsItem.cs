using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleBDGoodsItem : UIMonoBase
{
	public UIButton btnGoods;

	public Transform transBDRoleCardItem;

	public GameObject goSelect;

	public UIButton btnPurchase;

	public Transform Root;

	public GameObject goBgNormal;

	public Image imgBgCancel;

	public Image imgCost;

	public UITextMeshPro txtCost;

	public UITextMeshPro txtBuy;

	public GameObject goBgDisable;

	public Image imgCostDisable;

	public UITextMeshPro txtCostDisable;

	public UITextMeshPro txtBuyDisable;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnGoods = GetUIObjectByIndex<UIButton>(0);
		transBDRoleCardItem = GetUIObjectByIndex<Transform>(1);
		goSelect = GetUIObjectByIndex<Transform>(17).gameObject;
		btnPurchase = GetUIObjectByIndex<UIButton>(18);
		Root = UIMonoBase.FindUIObjectPath<Transform>(transform, "#btn_purchase/#Root");
		goBgNormal = GetUIObjectByIndex<Transform>(19).gameObject;
		imgBgCancel = GetUIObjectByIndex<Image>(20);
		imgCost = GetUIObjectByIndex<Image>(21);
		txtCost = GetUIObjectByIndex<UITextMeshPro>(22);
		txtBuy = GetUIObjectByIndex<UITextMeshPro>(23);
		goBgDisable = GetUIObjectByIndex<Transform>(24).gameObject;
		imgCostDisable = GetUIObjectByIndex<Image>(25);
		txtCostDisable = GetUIObjectByIndex<UITextMeshPro>(26);
		txtBuyDisable = GetUIObjectByIndex<UITextMeshPro>(27);
	}
}
