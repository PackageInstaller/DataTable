using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Base.HotSpringGame;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HotSpringMainUITask(string p1) : UITask("HotSpringMainUITask")
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HotSpringMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFestival2025EntryUIPrefab.prefab",
			m_index = 0,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "HotSpringMainUIController",
			m_attachPath = "./",
			m_attachLayerName = "HotSpringMainUILayer",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HotSpringMainUIController")
		}
	};

	public const string TaskName = "HotSpringMainUITask";

	private HotSpringMainUIController m_mainUICtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HotSpringMainUITask StartUITask(UIIntent p1 = null, Action p2 = null, Action<bool> p3 = null)
	{
		if (!FestivalSpUtils.CheckFestivalFunOpen(GameFunctionType.GameFunctionType_HotSpring, p2: true))
		{
			return null;
		}
		UIIntentReturnable p4 = new UIIntentReturnable(p1, "HotSpringMainUITask");
		if (!(UIManager.Instance.StartUITask(p4, p2: true, p3: false, p2, p3) is HotSpringMainUITask result))
		{
			Debug.LogError("start HotSpringMainUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		m_mainUICtrl.StopGetBroadcastInfo();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterEvent();
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		m_mainUICtrl.StopGetBroadcastInfo();
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_uiCtrlArray[0] != null)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as HotSpringMainUIController;
		}
		RegisterEvent();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
			m_mainUICtrl.UpdateBroadcast();
		}
		HotSpringGameUtil.UpdateRedPoint(p1: true);
		m_mainUICtrl.UpdateView();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
		new HotSpringGameCancelReqNetTask().Send(null);
	}

	private void RegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
			m_mainUICtrl.SetButtonClickListener("m_gameStartButton", OnGameStartButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_levelButton", OnLevelButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_likabilityButton", OnLikabilityButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_achievementButton", OnAchievementButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
		}
	}

	private void UnRegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", null);
			m_mainUICtrl.SetButtonClickListener("m_gameStartButton", null);
			m_mainUICtrl.SetButtonClickListener("m_levelButton", null);
			m_mainUICtrl.SetButtonClickListener("m_likabilityButton", null);
			m_mainUICtrl.SetButtonClickListener("m_achievementButton", null);
			m_mainUICtrl.SetButtonClickListener("m_explainButton", null);
		}
	}

	public void RefreshRedPoint()
	{
		HotSpringGameUtil.UpdateRedPoint();
	}

	private void OnCloseBtnClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnGameStartButtonClick(UIControllerBase p1)
	{
		int gameInfoId = GameStaticVar.gamePlayer._0024vde().ID;
		int num = HotSpringGameUtil.HardestLevelIdCanPlay();
		if (num == 0)
		{
			Debug.LogError("没有可以玩的关卡");
			return;
		}
		new HotSpringGameStartGameReqNetTask(num).Send((HotSpringGameStartGameReqNetTask hotSpringGameStartGameReqNetTask) =>
		{
			if (hotSpringGameStartGameReqNetTask.Result == 0)
			{
				GameInstance gameInstance = GameInstance._0024txc(hotSpringGameStartGameReqNetTask.m_randomRoles, hotSpringGameStartGameReqNetTask.m_startRandomSeed, gameInfoId, hotSpringGameStartGameReqNetTask.m_levelId);
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(FestivalSpUITask).Name);
					if (uITaskBase != null)
					{
						((FestivalSpUITask)uITaskBase).SetSceneActive(p1: false);
					}
					HotSpringGameMainUITask.StartUITask(m_currIntent, gameInstance, (bool flag) =>
					{
						if (flag)
						{
							Pause();
						}
						CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					});
				});
			}
		});
	}

	private void OnLevelButtonClick(UIControllerBase p1)
	{
		HotSpringLevelUITask.StartUITask();
	}

	private void OnLikabilityButtonClick(UIControllerBase p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(FestivalSpUITask).Name);
			if (uITaskBase != null)
			{
				((FestivalSpUITask)uITaskBase).SetSceneActive(p1: false);
			}
			HotSpringFavorabilityUITask.StartUITask(m_currIntent, (bool flag) =>
			{
				if (flag)
				{
					Pause();
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	private void OnAchievementButtonClick(UIControllerBase p1)
	{
		List<int> list = new List<int>();
		List<ILBGamePlayerProcessingMissionBase> p2 = new List<ILBGamePlayerProcessingMissionBase>();
		List<ConfigDataMissionInfo> p3 = new List<ConfigDataMissionInfo>();
		CommonActivityAchievementUITask.GetMissionList(MissionType.MissionType_HotSpringDaily, ref p2, ref p3);
		foreach (ILBGamePlayerProcessingMissionBase item in p2)
		{
			list.Add(item._0024Hje());
		}
		foreach (ConfigDataMissionInfo item2 in p3)
		{
			list.Add(item2.ID);
		}
		CommonActivityAchievementUITask.GetMissionList(MissionType.MissionType_HotSpring, ref p2, ref p3);
		foreach (ILBGamePlayerProcessingMissionBase item3 in p2)
		{
			list.Add(item3._0024Hje());
		}
		foreach (ConfigDataMissionInfo item4 in p3)
		{
			list.Add(item4.ID);
		}
		HotSpringAchievementUITask.StartUITask(m_currIntent, list, RefreshRedPoint, RefreshRedPoint);
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HotSpring);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_NewYearMap");
	}
}
