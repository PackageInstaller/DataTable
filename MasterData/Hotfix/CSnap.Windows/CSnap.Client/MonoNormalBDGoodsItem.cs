using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoNormalBDGoodsItem : UIMonoBase
{
	public UIButton btnGoods;

	public Transform transBDNormalCardItem;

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
		transBDNormalCardItem = GetUIObjectByIndex<Transform>(1);
		goSelect = GetUIObjectByIndex<Transform>(15).gameObject;
		btnPurchase = GetUIObjectByIndex<UIButton>(16);
		Root = UIMonoBase.FindUIObjectPath<Transform>(transform, "#btn_purchase/#Root");
		goBgNormal = GetUIObjectByIndex<Transform>(17).gameObject;
		imgBgCancel = GetUIObjectByIndex<Image>(18);
		imgCost = GetUIObjectByIndex<Image>(19);
		txtCost = GetUIObjectByIndex<UITextMeshPro>(20);
		txtBuy = GetUIObjectByIndex<UITextMeshPro>(21);
		goBgDisable = GetUIObjectByIndex<Transform>(22).gameObject;
		imgCostDisable = GetUIObjectByIndex<Image>(23);
		txtCostDisable = GetUIObjectByIndex<UITextMeshPro>(24);
		txtBuyDisable = GetUIObjectByIndex<UITextMeshPro>(25);
	}
}
