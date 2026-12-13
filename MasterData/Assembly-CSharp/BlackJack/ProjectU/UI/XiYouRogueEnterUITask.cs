using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueEnterUITask(string _1) : UITask(typeof(XiYouRogueEnterUITask).Name)
{
	private XiYouRogueEnterUIController m_mainCtrl;

	private XiYouRogueEnter3DController m_3dCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "XiYouRogueEnterUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRoguelikeEntranceUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "XiYouRogueEnter3DLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/XiYouJiSeries/Maps/XiYouJiSeries_Rukou_ABS/XiYouJiSeries_Rukou.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueEnterUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueEnterUIController"),
			m_ctrlName = "XiYouRogueEnterUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool IsRogueOpen()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_XiYouRogue))
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_XiyouRogue))
		{
			return false;
		}
		return true;
	}

	public static void StartRogue(UIIntent _1, Action<bool> _1 = null)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_XiYouRogue))
		{
			if (_1 != null)
			{
				_1(obj: false);
			}
			return;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_XiyouRogue))
		{
			if (_1 != null)
			{
				_1(obj: false);
			}
			return;
		}
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024TUD();
		if (xiyouGameInfo == null)
		{
			StartUITask(_1, _1);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			XiYouRogueUITask.StartUITask(_1, _1: false, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(XiYouRogueUITask));
			}, _1);
		});
	}

	public static XiYouRogueEnterUITask StartUITask(UIIntent _1, Action<bool> _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouRogueEnterUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) as XiYouRogueEnterUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		UnitySceneLayer unitySceneLayer = ((m_layerArray.Length > 1) ? (m_layerArray[1] as UnitySceneLayer) : null);
		if (unitySceneLayer != null)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
			GameObject[] rootGameObjects = unitySceneLayer.Scene.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (gameObject != null)
				{
					gameObject.SetActiveSafely(_1: true);
				}
			}
		}
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		WorldMapUtil.ShowScene();
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
		UnitySceneLayer unitySceneLayer = ((m_layerArray.Length > 1) ? (m_layerArray[1] as UnitySceneLayer) : null);
		if (!(unitySceneLayer != null))
		{
			return;
		}
		GameObject[] rootGameObjects = unitySceneLayer.Scene.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (gameObject != null)
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		GameObject gameObject = (m_layerArray[1] as UnitySceneLayer).UnitySceneRootObjs.get_Item(0);
		m_3dCtrl = GameObjectUtility.AddControllerToGameObject<XiYouRogueEnter3DController>(gameObject);
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XiYouRogueEnterUIController;
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_hintBtn", OnHintButtonClick);
			m_mainCtrl.SetButtonClickListener("m_playBtn", OnPlayButtonClick);
			m_mainCtrl.SetButtonClickListener("m_talentBtn", OnTalentButtonClick);
			m_mainCtrl.SetButtonClickListener("m_achieveBtn", OnAchieveButtonClick);
			m_mainCtrl.SetButtonClickListener("m_bossBtn", OnBossButtonClick);
			m_mainCtrl.SetButtonClickListener("m_startBtn", OnStartButtonClick);
			m_mainCtrl.SetButtonClickListener("m_difficultBtn", OnDifficultButtonClick);
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		ShowOrHideLayer(_1: true, m_layerArray[1]);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void UpdateView()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			WorldMapUtil.HideScene();
			if (!XiYouRogueEnterUIUtil.HavePlayPV())
			{
				XiYouRogueEnterUIUtil.SetPlayPVRedPoint();
				PlayPv(() =>
				{
					UpdatePanelForInit();
				});
			}
			else
			{
				UpdatePanelForInit();
			}
		}
		else
		{
			UpdatePanelInfo(_1: false);
		}
	}

	private void UpdatePanelForInit()
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		UpdatePanelInfo(_1: true);
	}

	private void UpdatePanelInfo(bool _1)
	{
		m_mainCtrl.UpdatePanelInfo(_1);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnHintButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_XiYouRogue);
	}

	private void OnPlayButtonClick(UIControllerBase _1)
	{
		PlayPv();
	}

	private void OnTalentButtonClick(UIControllerBase _1)
	{
		XiYouRogueTalentUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnAchieveButtonClick(UIControllerBase _1)
	{
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(XiYouRogueEnterUIUtil.GameId);
		CommonActivityAchievementUITask.StartUITask(m_currIntent, configDataXiyouGameInfo.MissionList, UpdateAchieveRedPoint);
	}

	private void UpdateAchieveRedPoint()
	{
		StartUpdatePipeLine();
	}

	private void OnBossButtonClick(UIControllerBase _1)
	{
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_XiYouBossChallenge, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024MZD())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XiYouGuardChallengeUnlockTip);
			return;
		}
		XiYouGuardChallengeUITask.StartUITask(CurrentIntent);
		Pause();
	}

	private void OnStartButtonClick(UIControllerBase _1)
	{
		EnableUIInput(false, false);
		m_3dCtrl.PlayOpenTimeLine(() =>
		{
			EnableUIInput(true, true);
			XiYouRogueEnterRelicsSelectUITask.StartUITask(m_currIntent, (bool flag) =>
			{
				if (flag)
				{
					Pause();
				}
				m_3dCtrl.HideOpenTimeLine();
			});
		});
	}

	private void OnDifficultButtonClick(UIControllerBase _1)
	{
		XiYouRogueDifficultUITask.StartUITask(m_currIntent);
	}

	private void PlayPv(Action _1 = null)
	{
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(XiYouRogueEnterUIUtil.GameId);
		if (configDataXiyouGameInfo == null)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataXiyouGameInfo.CutInVideoID);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_LongJuDao");
	}
}
