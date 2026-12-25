using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class StoreCusGiftBuyUITask(string p1) : UITask(typeof(StoreCusGiftBuyUITask).Name)
{
	private static string ParamStoreItemObj = "GiftStoreItem";

	private static string ParamStoreItemSelIdx = "CusSelIdx";

	private static string ParamStoreItemOnBuy = "StoreItemOnBuy";

	public StoreCusGiftBuyUICtrl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "StoreCusGiftBuyUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CatDiscount_ABS/CatDiscountPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "StoreCusGiftBuyUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StoreCusGiftBuyUICtrl"),
			m_ctrlName = "StoreCusGiftBuyUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static StoreCusGiftBuyUITask StartTask(object p1, int[] p2, Func<int[], bool, string, bool> p3 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(StoreCusGiftBuyUITask).Name);
		uIIntentCustom.SetParam(ParamStoreItemObj, p1);
		uIIntentCustom.SetParam(ParamStoreItemSelIdx, p2);
		uIIntentCustom.SetParam(ParamStoreItemOnBuy, p3);
		return UIManager.Instance.StartUITask(uIIntentCustom) as StoreCusGiftBuyUITask;
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		if (uIIntentCustom.TryGetParam(ParamStoreItemObj, out var p) && p is GiftWareItemData)
		{
			object p2 = null;
			uIIntentCustom.TryGetParam(ParamStoreItemSelIdx, out p2);
			m_mainCtrl.ShowGift((GiftWareItemData)p, (int[])p2);
		}
		if (uIIntentCustom.TryGetParam(ParamStoreItemOnBuy, out var p3))
		{
			m_mainCtrl.OnBuyConfirm = (Func<int[], bool, string, bool>)p3;
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as StoreCusGiftBuyUICtrl;
		}
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseUI);
		m_mainCtrl.OnBuyRet = OnBuyRet;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	public void OnBuyRet()
	{
		m_mainCtrl.OnClose(Pause, p2: false);
	}

	public void OnCloseUI(UIControllerBase p1)
	{
		m_mainCtrl.OnClose(Pause, p2: true);
	}
}
