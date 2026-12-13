using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class LevelDesUITask(string _1) : UITask(typeof(LevelDesUITask).Name)
{
	private LevelDesUIController m_mainCtrl;

	private ConfigDataBattleLevelInfo m_battleLevelInfo;

	private WayPointInfo m_tmpWayPointInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "LevelDescUILayer",
			m_layerResPath = ConstDefine.m_levelDescUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LevelDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LevelDesUIController"),
			m_ctrlName = "LevelDescUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static LevelDesUITask StartTask(ConfigDataBattleLevelInfo _1, ConfigDataWayPointEventInfo _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("LevelDesUITask");
		uIIntentCustom.SetParam("BattleLevelInfo", _1);
		uIIntentCustom.SetParam("WayPointEventInfo", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is LevelDesUITask result))
		{
			Debug.LogError("start LevelDesUITask erroe! ");
			return null;
		}
		return result;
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
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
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
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as LevelDesUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_enterButton", OnBattleButtonClick);
				m_mainCtrl.SetButtonClickListener("m_quitButton", OnQuitButtonClick);
			}
		}
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		m_battleLevelInfo = uIIntentCustom.GetClassParam<ConfigDataBattleLevelInfo>("BattleLevelInfo");
		ConfigDataWayPointEventInfo classParam = uIIntentCustom.GetClassParam<ConfigDataWayPointEventInfo>("WayPointEventInfo");
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			if (classParam != null)
			{
				m_mainCtrl.InitSerioInfo(classParam);
				UIProcess uIProcess = m_mainCtrl.CreateShowUIProcess();
				PlayUIProcess(uIProcess);
			}
			else
			{
				m_mainCtrl.InitLevelInfo(m_battleLevelInfo);
				UIProcess uIProcess2 = m_mainCtrl.CreateShowUIProcess();
				PlayUIProcess(uIProcess2);
			}
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnBattleButtonClick(UIControllerBase _1)
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, m_battleLevelInfo.ID))
		{
			Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_Level, m_battleLevelInfo.ID);
		}
	}

	private void OnQuitButtonClick(UIControllerBase _1)
	{
		if (m_battleLevelInfo != null)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.WorldMap_OnMoveToPreWayPoint, _1: true);
		}
		Stop();
	}

	private void HideOtherLayer()
	{
	}
}
