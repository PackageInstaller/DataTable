using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class AppointInfoTask(string p1) : UITask(typeof(AppointInfoTask).Name)
{
	private AppointInfoUIController m_mainCtrl;

	private AppointUnitInfo m_appointInfo;

	private List<AppointUnitInfo> m_infos = new List<AppointUnitInfo>();

	private List<int> m_chrIds = new List<int>();

	private int m_energyFishCount;

	private int m_sortLevel;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "AppointInfoUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodDelegatePrefab_ABS/SearchGodMaterialUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AppointInfoUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AppointInfoUIController"),
			m_ctrlName = "AppointInfoUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, AppointUnitInfo p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(AppointInfoTask).Name);
		uIIntentReturnable.SetParam("AppointUnitInfo", p2);
		_ = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is AppointInfoTask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_coveredButton", null);
			m_mainCtrl.EventGoToAction = null;
			m_mainCtrl.EventGoChgAction = null;
		}
		m_playerContext.GamePlayer._0024Npd(PlayerContext_OnEnergyChange);
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as AppointInfoUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_buttomImage", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_pasteButton", OnAppointCb);
			m_mainCtrl.SetButtonClickListener("m_subscribeButton", OnSortCb);
			m_mainCtrl.EventGoToAction = EventGoToAction;
			m_mainCtrl.EventGoChgAction = EventGoChgAction;
		}
		m_playerContext.GamePlayer._0024npd(PlayerContext_OnEnergyChange);
	}

	private void PlayerContext_OnEnergyChange(int p1, int p2)
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void EventGoChgAction(AppointUnitInfo p1)
	{
		m_appointInfo = p1;
	}

	private void EventGoToAction(AppointUnitInfo p1)
	{
		switch (p1.m_config.FunctionType)
		{
		case GameFunctionType.GameFunctionType_Rift:
		{
			ConfigDataRiftSectionInfo confRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1.m_unlockInfos.get_Item(0).m_sectionId);
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				Pause();
				RiftMapUITask.StartTaskAndOpenStageInfoPanel(m_currIntent, confRiftSectionInfo.ChapterInfo, confRiftSectionInfo);
			});
			break;
		}
		case GameFunctionType.GameFunctionType_CreateLife:
			CreateLifeUITask.StartTask(m_currIntent);
			Pause();
			break;
		case GameFunctionType.GameFunctionType_ExpInstance:
			ExpInstanceUITask.StartTask(m_currIntent);
			Pause();
			break;
		case GameFunctionType.GameFunctionType_SpiritLight:
			SpiritLightUITask.StartTask(m_currIntent);
			Pause();
			break;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		InitData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel(m_appointInfo, m_infos, m_chrIds);
		m_chrIds = null;
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_mainCtrl.CleanCache();
			Stop();
		});
		ReturnPrevUITask();
	}

	private void OnAppointCb(UIControllerBase p1)
	{
		List<int> chrIds = new List<int>();
		foreach (StaticActor selActor in m_mainCtrl.m_selActors)
		{
			chrIds.Add(selActor._0024IJC());
		}
		AppointUnitInfo curAppointInfo = m_mainCtrl.m_curAppointInfo;
		Action action = () =>
		{
			int p2 = 0;
			if (!GameStaticVar.gamePlayer._0024ThD(curAppointInfo.m_config.ID, m_mainCtrl.m_round, chrIds, out p2))
			{
				WorldMapUtil.HanleEnterLevelError(p2);
			}
			else
			{
				StartAppoint(curAppointInfo.m_config.ID, m_mainCtrl.m_round, m_energyFishCount, chrIds);
			}
		};
		if (curAppointInfo.m_config.FunctionType == GameFunctionType.GameFunctionType_CreateLife)
		{
			if (BagUtilty.ShowBagSoulFullWarning(CurrentIntent))
			{
				return;
			}
			new UIIntentReturnable((CurrentIntent is UIIntentReturnable) ? (CurrentIntent as UIIntentReturnable).PrevTaskIntent : null, typeof(AppointCancelUITask).Name);
			if (BagUtilty.CheckShowNearFullTip(CurrentIntent, p2: false, action))
			{
				return;
			}
		}
		action();
	}

	private void OnSortCb(UIControllerBase p1)
	{
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (!(p1 is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		m_appointInfo = uIIntentCustom.GetClassParam<AppointUnitInfo>("AppointUnitInfo");
		int appointLevel = LocalUserConfig.Instance.GetAppointLevel(m_appointInfo.m_config.AppointType);
		if (appointLevel != 0)
		{
			ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointLevel);
			if (configDataAppointInfo.AppointType == m_appointInfo.m_config.AppointType)
			{
				m_appointInfo = AppointUtils.GetAppointUnitInfo(configDataAppointInfo);
			}
			m_chrIds = AppointUtils.GetAppointIds(m_appointInfo.m_config.ID);
		}
	}

	private void InitData()
	{
		m_infos.Clear();
		foreach (KeyValuePair<int, ConfigDataAppointInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAppointInfo())
		{
			if (item.Value.AppointType == m_appointInfo.m_config.AppointType)
			{
				AppointUnitInfo appointUnitInfo = AppointUtils.GetAppointUnitInfo(item.Value);
				m_infos.Add(appointUnitInfo);
			}
		}
	}

	private void StartAppoint(int p1, int p2, int p3, List<int> p4)
	{
		AppointStartNetTask appointStartNetTask = new AppointStartNetTask(p1, p2, p3, p4);
		appointStartNetTask.EventOnStop += (Task task) =>
		{
			AppointStartNetTask appointStartNetTask2 = task as AppointStartNetTask;
			if (appointStartNetTask2.Result == 0)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.Appoint_StateChg);
				UIIntent uIIntent = ((m_currIntent is UIIntentReturnable) ? (m_currIntent as UIIntentReturnable).PrevTaskIntent : null);
				if (uIIntent.TargetTaskName == typeof(AppointMainUITask).Name)
				{
					uIIntent = ((uIIntent is UIIntentReturnable) ? (uIIntent as UIIntentReturnable).PrevTaskIntent : null);
				}
				if (uIIntent == null)
				{
					uIIntent = WorldMapUITask.Instance.CurrentIntent;
				}
				AppointCancelUITask.StartUITask(uIIntent);
				LocalUserConfig.Instance.AddAppointLevel(m_appointInfo.m_config.AppointType, p1);
				AppointUtils.SetAppointIds(ConfigDataLoader.Instance.GetConfigDataAppointInfo(p1).ID, p4);
				Stop();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(appointStartNetTask2.Result);
			}
		};
		appointStartNetTask.Start();
	}
}
