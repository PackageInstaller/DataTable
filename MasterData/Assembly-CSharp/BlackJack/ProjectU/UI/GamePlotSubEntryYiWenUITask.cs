using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public sealed class GamePlotSubEntryYiWenUITask(string _1) : UITask(typeof(GamePlotSubEntryYiWenUITask).Name)
{
	private static string ParamKey_CatalogInfoId = "catalogInfoId";

	private static string ParamKey_TabId = "1";

	private GamePlotSubEntryYiWenUIController m_mainCtrl;

	private int m_catalogInfoId;

	private int m_tabId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GamePlotSubEntryYiWenUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SingleStoryRiftPrefab_ABS/JiuZhouZhiYiUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GamePlotSubEntryYiWenUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GamePlotSubEntryYiWenUIController"),
			m_ctrlName = "GamePlotSubEntryYiWenUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GamePlotSubEntryYiWenUITask StartUITask(UIIntent _1, int _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "GamePlotSubEntryYiWenUITask");
		uIIntentReturnable.SetParam(ParamKey_CatalogInfoId, _1);
		uIIntentReturnable.SetParam(ParamKey_TabId, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as GamePlotSubEntryYiWenUITask;
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentReturnable uIIntentReturnable)
		{
			m_catalogInfoId = uIIntentReturnable.GetStructParam<int>(ParamKey_CatalogInfoId);
			m_tabId = uIIntentReturnable.GetStructParam<int>(ParamKey_TabId);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCloseBtnClick = null;
			m_mainCtrl.ActionOnItemClick = null;
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GamePlotSubEntryYiWenUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCloseBtnClick = OnBackBtnClick;
			m_mainCtrl.ActionOnItemClick = OnItemClick;
		}
	}

	private void AutomationInitUIControllers()
	{
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ShowUI(m_catalogInfoId, m_tabId);
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBackBtnClick()
	{
		m_mainCtrl.CloseUI(() =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnItemClick(int _1, int _1)
	{
		ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(_1);
		if (configDataStorySumCatalogInfo != null && configDataStorySumCatalogInfo.IsNewCollection)
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_StorySummaryEntrance;
			if (!gamePlayer._0024lUd(gameFunctionType, _1))
			{
				gamePlayer._0024NUd(gameFunctionType, _1);
				ActivityIntegrationEntryUtility.UpdateStorySummaryRedPoint();
			}
		}
		GamePlotDetailUITask.StartUITask(CurrentIntent, _1);
		Pause();
	}
}
