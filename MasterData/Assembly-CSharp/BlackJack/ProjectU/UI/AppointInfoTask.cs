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

public class AppointInfoTask(string _1) : UITask(typeof(AppointInfoTask).Name)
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

	public static void StartUITask(UIIntent _1, AppointUnitInfo _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(AppointInfoTask).Name);
		uIIntentReturnable.SetParam("AppointUnitInfo", _1);
		_ = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is AppointInfoTask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_coveredButton", null);
			m_mainCtrl.EventGoToAction = null;
			m_mainCtrl.EventGoChgAction = null;
		}
		m_playerContext.GamePlayer._0024IJd(PlayerContext_OnEnergyChange);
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
		m_playerContext.GamePlayer._0024iJd(PlayerContext_OnEnergyChange);
	}

	private void PlayerContext_OnEnergyChange(int _1, int _1)
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void EventGoChgAction(AppointUnitInfo _1)
	{
		m_appointInfo = _1;
	}

	private void EventGoToAction(AppointUnitInfo _1)
	{
		switch (_1.m_config.FunctionType)
		{
		case GameFunctionType.GameFunctionType_Rift:
		{
			ConfigDataRiftSectionInfo confRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1.m_unlockInfos.get_Item(0).m_sectionId);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel(m_appointInfo, m_infos, m_chrIds);
		m_chrIds = null;
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			m_mainCtrl.CleanCache();
			Stop();
		});
		ReturnPrevUITask();
	}

	private void OnAppointCb(UIControllerBase _1)
	{
		List<int> chrIds = new List<int>();
		foreach (StaticActor selActor in m_mainCtrl.m_selActors)
		{
			chrIds.Add(selActor._0024QeC());
		}
		AppointUnitInfo curAppointInfo = m_mainCtrl.m_curAppointInfo;
		Action action = () =>
		{
			int _2 = 0;
			if (!GameStaticVar.gamePlayer._0024tbD(curAppointInfo.m_config.ID, m_mainCtrl.m_round, chrIds, out _2))
			{
				WorldMapUtil.HanleEnterLevelError(_2);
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
			if (BagUtilty.CheckShowNearFullTip(CurrentIntent, _1: false, action))
			{
				return;
			}
		}
		action();
	}

	private void OnSortCb(UIControllerBase _1)
	{
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (!(_1 is UIIntentCustom uIIntentCustom))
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

	private void StartAppoint(int _1, int _1, int _1, List<int> _1)
	{
		AppointStartNetTask appointStartNetTask = new AppointStartNetTask(_1, _1, _1, _1);
		appointStartNetTask.EventOnStop += (Task task) =>
		{
			AppointStartNetTask appointStartNetTask2 = task as AppointStartNetTask;
			if (appointStartNetTask2.Result == 0)
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.Appoint_StateChg);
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
				LocalUserConfig.Instance.AddAppointLevel(m_appointInfo.m_config.AppointType, _1);
				AppointUtils.SetAppointIds(ConfigDataLoader.Instance.GetConfigDataAppointInfo(_1).ID, _1);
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
