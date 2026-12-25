using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class EnchantmentSuitableCharactersUITask(string p1) : UITask(typeof(EnchantmentSuitableCharactersUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EnchantmentSuitableCharactersUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/RecommendTipPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EnchantmentSuitableCharactersUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EnchantmentSuitableCharactersUIController"),
			m_ctrlName = "EnchantmentSuitableCharactersUIController"
		}
	};

	private ConfigDataItemInfo m_itemInfo;

	private ConfigDataEnchantmentScrollInfo m_enchInfo;

	private EnchantmentSuitableCharactersUIController m_mainController;

	private const string m_intentParamItemInfo = "ItemInfo";

	private const string m_intentParamEnchInfo = "EnchInfo";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static EnchantmentSuitableCharactersUITask StartTask(UIIntent p1, int p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p2);
		if (configDataItemInfo == null || configDataEnchantmentScrollInfo == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(EnchantmentSuitableCharactersUITask).Name);
		uIIntentReturnable.SetParam("ItemInfo", configDataItemInfo);
		uIIntentReturnable.SetParam("EnchInfo", configDataEnchantmentScrollInfo);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as EnchantmentSuitableCharactersUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return base.IsNeedUpdateDataCache();
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return base.IsNeedLoadDynamicRes();
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainController = m_uiCtrlArray[0] as EnchantmentSuitableCharactersUIController;
		}
		if (m_mainController != null)
		{
			m_mainController.EventOnClose += OnClose;
		}
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainController != null)
		{
			m_mainController.EventOnClose -= OnClose;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainController.UpdateUIController(m_itemInfo, m_enchInfo);
			PlayUIProcess(m_mainController.CreateShowPanelState(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				m_mainController.UpdateView();
			});
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnClose()
	{
		Stop();
		ReturnPrevUITask();
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_itemInfo = uIIntentCustom.GetClassParam<ConfigDataItemInfo>("ItemInfo");
			m_enchInfo = uIIntentCustom.GetClassParam<ConfigDataEnchantmentScrollInfo>("EnchInfo");
		}
	}
}
