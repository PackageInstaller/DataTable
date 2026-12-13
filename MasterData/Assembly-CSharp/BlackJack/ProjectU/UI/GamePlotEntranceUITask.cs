using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public sealed class GamePlotEntranceUITask(string _1) : UITask(typeof(GamePlotEntranceUITask).Name)
{
	private GamePlotEntranceUIController m_mainCtrl;

	private int m_currentTabIdx;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GamePlotEntranceUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SingleStoryRiftPrefab_ABS/SingleStoryRiftLevelUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GamePlotEntranceUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GamePlotEntranceUIController"),
			m_ctrlName = "GamePlotEntranceUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("gameplot", "机剧情汇总入口UITask", new string[] { "prevIntent" })]
	public static GamePlotEntranceUITask StartUITaskGM(UIIntent _1)
	{
		_1 = WorldMapUITask.Instance.CurrentIntent;
		WorldMapUITask.Instance.Pause();
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "GamePlotEntranceUITask");
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as GamePlotEntranceUITask;
	}

	public static GamePlotEntranceUITask StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "GamePlotEntranceUITask");
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as GamePlotEntranceUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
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
			m_mainCtrl = m_uiCtrlArray[0] as GamePlotEntranceUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCloseBtnClick = OnBackBtnClick;
			m_mainCtrl.ActionOnQuickMenuBtnClick = OnQuickMenuBtnClick;
			m_mainCtrl.ActionOnSubEntryClick = OnSubEntryClick;
			m_mainCtrl.ActionOnEntryTabClick = OnSubTabClicked;
		}
	}

	private void AutomationInitUIControllers()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateProcess(_1: true));
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ShowUI(m_currentTabIdx);
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBackBtnClick()
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.CreateProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnQuickMenuBtnClick()
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnSubEntryClick(int _1)
	{
		ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(_1);
		if (configDataStorySumCatalogInfo == null)
		{
			return;
		}
		int tabCatalogInfoIdByTabIdx = GamePlotUtil.GetTabCatalogInfoIdByTabIdx(m_currentTabIdx);
		if (_1 == 10300 && configDataStorySumCatalogInfo.ChildIds.Count > 0)
		{
			GamePlotSubEntryShenMoUITask.StartUITask(CurrentIntent, _1, tabCatalogInfoIdByTabIdx);
			Pause();
			return;
		}
		if ((_1 == 40100 || _1 == 40200 || _1 == 40300) && configDataStorySumCatalogInfo.ChildIds.Count > 0)
		{
			GamePlotSubEntryYiWenUITask.StartUITask(CurrentIntent, _1, tabCatalogInfoIdByTabIdx);
			Pause();
			return;
		}
		int num = configDataStorySumCatalogInfo.ItemIds.FirstOrDefault();
		GamePlotDetailUITask.StartUITask(CurrentIntent, num);
		if (configDataStorySumCatalogInfo.IsNewCollection)
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_StorySummaryEntrance;
			if (!gamePlayer._0024vzd(gameFunctionType, num))
			{
				gamePlayer._0024Xzd(gameFunctionType, num);
				ActivityIntegrationEntryUtility.UpdateStorySummaryRedPoint();
			}
		}
		Pause();
	}

	private void OnSubTabClicked(int _1)
	{
		m_currentTabIdx = _1;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateProgress();
		}
	}
}
