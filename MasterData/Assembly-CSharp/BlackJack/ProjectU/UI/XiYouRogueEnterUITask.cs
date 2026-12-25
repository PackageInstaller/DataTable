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

public class XiYouRogueEnterUITask(string p1) : UITask(typeof(XiYouRogueEnterUITask).Name)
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

	public static void StartRogue(UIIntent p1, Action<bool> p2 = null)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_XiYouRogue))
		{
			if (p2 != null)
			{
				p2(obj: false);
			}
			return;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_XiyouRogue))
		{
			if (p2 != null)
			{
				p2(obj: false);
			}
			return;
		}
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
		if (xiyouGameInfo == null)
		{
			StartUITask(p1, p2);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			XiYouRogueUITask.StartUITask(p1, p2: false, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(XiYouRogueUITask));
			}, p2);
		});
	}

	public static XiYouRogueEnterUITask StartUITask(UIIntent p1, Action<bool> p2 = null, Action p3 = null)
	{
		UIIntentReturnable p4 = new UIIntentReturnable(p1, typeof(XiYouRogueEnterUITask).Name);
		return UIManager.Instance.StartUITask(p4, p2: true, p3: false, p3, p2) as XiYouRogueEnterUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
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
					gameObject.SetActiveSafely(p2: true);
				}
			}
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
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
				gameObject.SetActiveSafely(p2: false);
			}
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		GameObject p = (m_layerArray[1] as UnitySceneLayer).UnitySceneRootObjs.get_Item(0);
		m_3dCtrl = GameObjectUtility.AddControllerToGameObject<XiYouRogueEnter3DController>(p);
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
		ShowOrHideLayer(p1: true, m_layerArray[1]);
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
			UpdatePanelInfo(p1: false);
		}
	}

	private void UpdatePanelForInit()
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		UpdatePanelInfo(p1: true);
	}

	private void UpdatePanelInfo(bool p1)
	{
		m_mainCtrl.UpdatePanelInfo(p1);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnHintButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_XiYouRogue);
	}

	private void OnPlayButtonClick(UIControllerBase p1)
	{
		PlayPv();
	}

	private void OnTalentButtonClick(UIControllerBase p1)
	{
		XiYouRogueTalentUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnAchieveButtonClick(UIControllerBase p1)
	{
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(XiYouRogueEnterUIUtil.GameId);
		CommonActivityAchievementUITask.StartUITask(m_currIntent, configDataXiyouGameInfo.MissionList, UpdateAchieveRedPoint);
	}

	private void UpdateAchieveRedPoint()
	{
		StartUpdatePipeLine();
	}

	private void OnBossButtonClick(UIControllerBase p1)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_XiYouBossChallenge, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024uGe())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XiYouGuardChallengeUnlockTip);
			return;
		}
		XiYouGuardChallengeUITask.StartUITask(CurrentIntent);
		Pause();
	}

	private void OnStartButtonClick(UIControllerBase p1)
	{
		EnableUIInput(p1: false, p2: false);
		m_3dCtrl.PlayOpenTimeLine(() =>
		{
			EnableUIInput(p1: true, p2: true);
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

	private void OnDifficultButtonClick(UIControllerBase p1)
	{
		XiYouRogueDifficultUITask.StartUITask(m_currIntent);
	}

	private void PlayPv(Action p1 = null)
	{
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(XiYouRogueEnterUIUtil.GameId);
		if (configDataXiyouGameInfo == null)
		{
			if (p1 != null)
			{
				p1();
			}
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataXiyouGameInfo.CutInVideoID);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (p1 != null)
				{
					p1();
				}
			});
		}
		else if (p1 != null)
		{
			p1();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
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
