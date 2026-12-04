using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoOldBattleStoreMainPanelController : UIMonoBase
{
	public Image imgCurrency;

	public UITextMeshPro txtCurrency;

	public UIButton btnClose;

	public Transform BuildDeckRoot;

	public UIList_New listMenuTab;

	public UIButton btnRefresh;

	public GameObject goRefreshFree;

	public UITextMeshPro txtRefreshTimes;

	public GameObject goRefreshPurchase;

	public UITextMeshPro txtRefreshCost;

	public GameObject goRefrshTip;

	public UITextMeshPro txtRefreshTip;

	public UIScrollView scrollGoodsPanel;

	public GameObject goSelectEmpty;

	public GameObject goSelectInfo;

	public GameObject goBdIconItem;

	public GameObject goBaseRole;

	public UITextMeshPro txtBaseRole;

	public Transform maskRole;

	public Image imgRoleIcon;

	public UITextMeshPro txtName;

	public Transform grpTag;

	public UITextMeshPro txtTagName;

	public UITextMeshPro txtDesc;

	public GameObject goPrice;

	public Image imgBuyCost;

	public UITextMeshPro txtBuyCost;

	public UIButton btnConfirm;

	public GameObject goBgSell;

	public GameObject goBgBuy;

	public UITextMeshPro txtEnter;

	public GameObject goBuyTip;

	public GameObject goBuyTipGrey;

	public GameObject goBuyTipCD;

	public UITextMeshPro txtBuyTipGrey;

	public UITextMeshPro txtBuyTipCD;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgCurrency = GetUIObjectByIndex<Image>(0);
		txtCurrency = GetUIObjectByIndex<UITextMeshPro>(1);
		btnClose = GetUIObjectByIndex<UIButton>(2);
		BuildDeckRoot = GetUIObjectByIndex<Transform>(3);
		listMenuTab = GetUIObjectByIndex<UIList_New>(22);
		btnRefresh = GetUIObjectByIndex<UIButton>(25);
		goRefreshFree = GetUIObjectByIndex<Transform>(26).gameObject;
		txtRefreshTimes = GetUIObjectByIndex<UITextMeshPro>(27);
		goRefreshPurchase = GetUIObjectByIndex<Transform>(28).gameObject;
		txtRefreshCost = GetUIObjectByIndex<UITextMeshPro>(29);
		goRefrshTip = GetUIObjectByIndex<Transform>(30).gameObject;
		txtRefreshTip = GetUIObjectByIndex<UITextMeshPro>(31);
		scrollGoodsPanel = GetUIObjectByIndex<UIScrollView>(32);
		goSelectEmpty = GetUIObjectByIndex<Transform>(33).gameObject;
		goSelectInfo = GetUIObjectByIndex<Transform>(34).gameObject;
		goBdIconItem = GetUIObjectByIndex<Transform>(35).gameObject;
		goBaseRole = GetUIObjectByIndex<Transform>(36).gameObject;
		txtBaseRole = GetUIObjectByIndex<UITextMeshPro>(37);
		maskRole = GetUIObjectByIndex<Transform>(38);
		imgRoleIcon = GetUIObjectByIndex<Image>(39);
		txtName = GetUIObjectByIndex<UITextMeshPro>(40);
		grpTag = GetUIObjectByIndex<Transform>(41);
		txtTagName = GetUIObjectByIndex<UITextMeshPro>(42);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(43);
		goPrice = GetUIObjectByIndex<Transform>(44).gameObject;
		imgBuyCost = GetUIObjectByIndex<Image>(45);
		txtBuyCost = GetUIObjectByIndex<UITextMeshPro>(46);
		btnConfirm = GetUIObjectByIndex<UIButton>(47);
		goBgSell = GetUIObjectByIndex<Transform>(48).gameObject;
		goBgBuy = GetUIObjectByIndex<Transform>(49).gameObject;
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(50);
		goBuyTip = GetUIObjectByIndex<Transform>(51).gameObject;
		goBuyTipGrey = GetUIObjectByIndex<Transform>(52).gameObject;
		goBuyTipCD = GetUIObjectByIndex<Transform>(53).gameObject;
		txtBuyTipGrey = GetUIObjectByIndex<UITextMeshPro>(54);
		txtBuyTipCD = GetUIObjectByIndex<UITextMeshPro>(55);
	}
}
