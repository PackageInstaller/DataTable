using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FengShenYanYiPlotMainUITask(string _1) : UITask("FengShenYanYiPlotMainUITask")
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FengShenYanYiPlotMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenMainUIPrefab.prefab",
			m_index = 0,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FengShenYanYiPlotUnitySceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/QianNv01Series/Maps/Camp_Ding_ABS/Camp_Ding.unity",
			m_index = 1,
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "FengShenYanYiPlotMainUIController",
			m_attachPath = "./",
			m_attachLayerName = "FengShenYanYiPlotMainUILayer",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenYanYiPlotMainUIController")
		}
	};

	public const string TaskName = "FengShenYanYiPlotMainUITask";

	public const string ParamKey4IsBattleWin = "IsBattleWin";

	public const string ParamKey4IsWinBefore = "IsWinBefore";

	public const string ParamKey4LevelID = "BattleID";

	private FengShenYanYiPlotMainUIController m_mainUICtrl;

	private FengShenYanYiPlotUnitySceneController m_unitySceneController;

	private UnitySceneLayer m_unitySceneLayer;

	private int m_preLevelID;

	private bool m_isWin;

	private bool m_isWinBefore;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FengShenYanYiPlotMainUITask StartUITask(UIIntent _1 = null, int _1 = 0, bool _1 = false, bool _1 = false, Action _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "FengShenYanYiPlotMainUITask");
		uIIntentReturnable.SetParam("BattleID", _1);
		uIIntentReturnable.SetParam("IsBattleWin", _1);
		uIIntentReturnable.SetParam("IsWinBefore", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) is FengShenYanYiPlotMainUITask result))
		{
			Debug.LogError("start FengShenYanYiPlotMainUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		WorldMapUtil.HideScene();
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterEvent();
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		WorldMapUtil.ShowScene();
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void OnLoadStaticResCompleted()
	{
		if (m_layerArray.Length > 1 && m_layerArray[1] != null)
		{
			m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
			InitUnitySceneLayerInfo(m_unitySceneLayer);
		}
		base.OnLoadStaticResCompleted();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray.Length >= 2)
		{
			SceneLayerBase sceneLayerBase = m_layerArray[1];
			if (sceneLayerBase != null)
			{
				ShowOrHideLayer(_1: true, sceneLayerBase);
			}
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_uiCtrlArray[0] != null)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as FengShenYanYiPlotMainUIController;
		}
		RegisterEvent();
	}

	protected override void UpdateView()
	{
		if (FengShenYanYiPlotUtil.IsFirstEnterActivity())
		{
			PlayPV(() =>
			{
				StartBattle(FengShenYanYiPlotUtil.GetAllUnrealSeaLevelInfos().get_Item(0));
				FengShenYanYiPlotUtil.SetUnlockedSectionVisited(FengShenYanYiPlotUtil.GetAllUnrealSeaInfos().get_Item(0).ID);
			});
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		List<ConfigDataUnrealSeaInfo> allUnrealSeaInfos = FengShenYanYiPlotUtil.GetAllUnrealSeaInfos();
		int currentUnlockLevelID = FengShenYanYiPlotUtil.GetCurrentUnlockLevelID();
		int currentChapterNum = FengShenYanYiPlotUtil.GetLevelNumByID(currentUnlockLevelID);
		int levelNumByID = FengShenYanYiPlotUtil.GetLevelNumByID(m_preLevelID);
		if (m_preLevelID != 0 && levelNumByID < allUnrealSeaInfos.Count)
		{
			if (m_isWin && !m_isWinBefore)
			{
				m_mainUICtrl.UpdateView(currentUnlockLevelID);
				m_unitySceneController.UpdateView(Math.Max(1, currentChapterNum - 1));
				PostDelayTicksExecuteAction(() =>
				{
					m_unitySceneController.SwitchChapter(currentChapterNum);
				}, 5uL);
			}
			else
			{
				m_mainUICtrl.UpdateView(m_preLevelID);
				m_unitySceneController.UpdateView(levelNumByID);
			}
		}
		else
		{
			m_mainUICtrl.UpdateView(currentUnlockLevelID);
			m_unitySceneController.UpdateView(currentChapterNum);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_preLevelID = uIIntentCustom.GetStructParam<int>("BattleID");
			m_isWin = uIIntentCustom.GetStructParam<bool>("IsBattleWin");
			m_isWinBefore = uIIntentCustom.GetStructParam<bool>("IsWinBefore");
		}
	}

	private void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.TeamCamp_Enter, OnTeamCampEnter);
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
			m_mainUICtrl.SetButtonClickListener("m_shopButton", OnShopButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_cardButton", OnCardBtnClick);
			m_mainUICtrl.EventOnLevelButtonClick += OnChapterButtonClick;
			m_mainUICtrl.EventOnBattleStartButtonClick += OnBattleStartButtonClick;
		}
		if (m_unitySceneController != null)
		{
			m_unitySceneController.EventOnDingClick += OnDingClick;
		}
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.TeamCamp_Enter, OnTeamCampEnter);
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", null);
			m_mainUICtrl.SetButtonClickListener("m_shopButton", null);
			m_mainUICtrl.SetButtonClickListener("m_cardButton", null);
			m_mainUICtrl.EventOnLevelButtonClick -= OnChapterButtonClick;
			m_mainUICtrl.EventOnBattleStartButtonClick -= OnBattleStartButtonClick;
		}
		if (m_unitySceneController != null)
		{
			m_unitySceneController.EventOnDingClick -= OnDingClick;
		}
	}

	private void InitUnitySceneLayerInfo(UnitySceneLayer _1)
	{
		GameObject gameObject = _1.UnitySceneRootObjs.get_Item(0);
		LayerLayoutDesc component = gameObject.GetComponent<LayerLayoutDesc>();
		_1.gameObject.AddComponent<LayerLayoutDesc>().Priority = component.Priority;
		m_unitySceneController = GameObjectUtility.AddControllerToGameObject<FengShenYanYiPlotUnitySceneController>(gameObject);
	}

	private void PlayPV(Action _1 = null)
	{
		int video = FengShenYanYiPlotUtil.GetActivityConfigData().Video;
		if (video <= 0)
		{
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(video);
		CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void StartBattle(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (!FengShenYanYiPlotUtil.IsActivityOpen(_1: true))
		{
			return;
		}
		int num = _1.FirstEnergySuccess;
		if (GameStaticVar.gamePlayer._0024WTD(_1.ID))
		{
			num = _1.EnergySuccess;
		}
		if (!m_playerContext.GamePlayer._0024bDD(num))
		{
			TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
			BuyEnergyUITask.StartUITask();
			return;
		}
		UnRealSeaBattleReqNetTask netTask = new UnRealSeaBattleReqNetTask(FengShenYanYiPlotUtil.GetActivityInfo()._0024dCe(), _1);
		netTask.EventOnStop += delegate
		{
			if (!netTask.IsNetworkError && netTask.Result == 0)
			{
				BattleStaticVar.PreIntent = (m_currIntent as UIIntentReturnable)?.PrevTaskIntent;
			}
		};
		netTask.Start();
	}

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null })
			{
				ReturnPrevUITask((bool flag2) =>
				{
					if (flag2)
					{
						Stop();
					}
				});
			}
			else
			{
				Stop();
			}
		});
	}

	private void OnChapterButtonClick(int _1)
	{
		m_unitySceneController.SwitchChapter(_1);
	}

	private void OnShopButtonClick(UIControllerBase _1)
	{
		if (!FengShenYanYiPlotUtil.IsActivityOpen(_1: true))
		{
			return;
		}
		ILBOperationalActivityBase activityInfo = FengShenYanYiPlotUtil.GetActivityInfo();
		if (activityInfo == null)
		{
			Debug.LogError("活动信息为空！ 活动类型：OperationalActivityType_FengShenStory");
			return;
		}
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(activityInfo._0024dCe());
		if (!storeId.HasValue)
		{
			Debug.LogError("活动商店id为空！ 活动类型：OperationalActivityType_FengShenStory");
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(storeId.Value, m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
				Pause();
			});
		});
	}

	private void OnDingClick()
	{
		m_mainUICtrl.ShowTips();
	}

	private void OnBattleStartButtonClick(ConfigDataUnrealSeaLevelInfo _1)
	{
		StartBattle(_1);
	}

	private void OnTeamCampEnter()
	{
		Stop();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_M_Shi");
	}

	private void OnCardBtnClick(UIControllerBase _1)
	{
		OperateActivityUIUtil.JumpToSelectCard(OperationalActivityType.OperationalActivityType_FengShenStory, m_currIntent, Stop);
	}
}
