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

public sealed class GamePlotEntranceUITask(string p1) : UITask(typeof(GamePlotEntranceUITask).Name)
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
	public static GamePlotEntranceUITask StartUITaskGM(UIIntent p1)
	{
		p1 = WorldMapUITask.Instance.CurrentIntent;
		WorldMapUITask.Instance.Pause();
		UIIntentReturnable p2 = new UIIntentReturnable(p1, "GamePlotEntranceUITask");
		return UIManager.Instance.StartUITask(p2, p2: true) as GamePlotEntranceUITask;
	}

	public static GamePlotEntranceUITask StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, "GamePlotEntranceUITask");
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as GamePlotEntranceUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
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
		return base.OnResume(p1, p2);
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
			PlayUIProcess(m_mainCtrl.CreateProcess(p1: true));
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
		PlayUIProcess(m_mainCtrl.CreateProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
		});
	}

	private void OnQuickMenuBtnClick()
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnSubEntryClick(int p1)
	{
		ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(p1);
		if (configDataStorySumCatalogInfo == null)
		{
			return;
		}
		int tabCatalogInfoIdByTabIdx = GamePlotUtil.GetTabCatalogInfoIdByTabIdx(m_currentTabIdx);
		if (p1 == 10300 && configDataStorySumCatalogInfo.ChildIds.Count > 0)
		{
			GamePlotSubEntryShenMoUITask.StartUITask(CurrentIntent, p1, tabCatalogInfoIdByTabIdx);
			Pause();
			return;
		}
		if ((p1 == 40100 || p1 == 40200 || p1 == 40300) && configDataStorySumCatalogInfo.ChildIds.Count > 0)
		{
			GamePlotSubEntryYiWenUITask.StartUITask(CurrentIntent, p1, tabCatalogInfoIdByTabIdx);
			Pause();
			return;
		}
		int p2 = configDataStorySumCatalogInfo.ItemIds.FirstOrDefault();
		GamePlotDetailUITask.StartUITask(CurrentIntent, p2);
		if (configDataStorySumCatalogInfo.IsNewCollection)
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			GameFunctionType p3 = GameFunctionType.GameFunctionType_StorySummaryEntrance;
			if (!gamePlayer._0024xaD(p3, p2))
			{
				gamePlayer._0024ZaD(p3, p2);
				ActivityIntegrationEntryUtility.UpdateStorySummaryRedPoint();
			}
		}
		Pause();
	}

	private void OnSubTabClicked(int p1)
	{
		m_currentTabIdx = p1;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateProgress();
		}
	}
}
