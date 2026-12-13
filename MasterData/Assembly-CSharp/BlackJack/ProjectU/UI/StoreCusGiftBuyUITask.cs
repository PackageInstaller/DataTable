using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class StoreCusGiftBuyUITask(string _1) : UITask(typeof(StoreCusGiftBuyUITask).Name)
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

	public static StoreCusGiftBuyUITask StartTask(object _1, int[] _1, Func<int[], bool, string, bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(StoreCusGiftBuyUITask).Name);
		uIIntentCustom.SetParam(ParamStoreItemObj, _1);
		uIIntentCustom.SetParam(ParamStoreItemSelIdx, _1);
		uIIntentCustom.SetParam(ParamStoreItemOnBuy, _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as StoreCusGiftBuyUITask;
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		if (uIIntentCustom.TryGetParam(ParamStoreItemObj, out var ) &&  is GiftWareItemData)
		{
			object _2 = null;
			uIIntentCustom.TryGetParam(ParamStoreItemSelIdx, out _2);
			m_mainCtrl.ShowGift((GiftWareItemData), (int[])_2);
		}
		if (uIIntentCustom.TryGetParam(ParamStoreItemOnBuy, out var _3))
		{
			m_mainCtrl.OnBuyConfirm = (Func<int[], bool, string, bool>)_3;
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
		m_mainCtrl.OnClose(Pause, _1: false);
	}

	public void OnCloseUI(UIControllerBase _1)
	{
		m_mainCtrl.OnClose(Pause, _1: true);
	}
}
