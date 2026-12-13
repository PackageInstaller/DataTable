using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public sealed class OldRegionTeamUITask(string _1) : UITask(typeof(OldRegionTeamUITask).Name)
{
	private OldRegionTeamUIController m_mainCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private OldRegionTeamceneController m_sceneCtrl;

	private PlayerCurrencyUIController m_playerCurrency;

	private ConfigDataOldRegionCopyInfo m_singleCopyInfo;

	private ConfigDataOldRegionLevelInfo m_curOldLevelInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "OldRegionTeamUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/OldAreaTianJianPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "OldRegionTeamSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/ShenyuanWarScene/Maps/QiyuanTianQian_ABS/QiyuanTianQian.unity"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "OldRegionTeamUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OldRegionTeamUIController"),
			m_ctrlName = "OldRegionTeamUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "OldRegionTeamUILayer",
			m_attachPath = "./PlayerCurrency",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static OldRegionTeamUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(OldRegionTeamUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is OldRegionTeamUITask result))
		{
			Debug.LogError("start OldRegionTeamUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		WorldMapUtil.HideScene();
		CampMapTask.PauseHudUITask();
		InintFromIntent(_1 as UIIntentCustom);
		HandleUIAudioChange();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		ActiveLayer(_1: false);
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		WorldMapUtil.HideScene();
		CampMapTask.PauseHudUITask();
		ActiveLayer(_1: true);
		InintFromIntent(_1 as UIIntentCustom);
		HandleUIAudioChange();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudioChange();
		return base.OnNewIntent(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void StartLoadStaticRes()
	{
		if (!string.IsNullOrEmpty(m_singleCopyInfo.OpenedBgPath))
		{
			LayerDescArray[1].m_layerResPath = m_singleCopyInfo.OpenedBgPath;
		}
		base.StartLoadStaticRes();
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
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as OldRegionTeamUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnLeaveBtnCb);
			m_mainCtrl.SetButtonClickListener("m_secretStoryButton", OnSecretStoryBtnCb);
			m_mainCtrl.SetButtonClickListener("m_groupButton", OnEventEnter);
			m_mainCtrl.SetButtonClickListener("m_rankButton", OnRankBtnCb);
			m_mainCtrl.SetButtonClickListener("m_teamingButton", OnTeamBtnCb);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", OnSweepBtnCb);
		}
		m_playerCurrency = m_uiCtrlArray[1] as PlayerCurrencyUIController;
		if (null != m_playerCurrency)
		{
			m_playerCurrency.InitCurrencyInfo(ShowCurrencyType.Energy);
			m_playerCurrency.UpdatePlayerResource();
		}
		if (m_layerArray.Length > 1)
		{
			m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<OldRegionTeamceneController>(m_unitySceneLayer.gameObject);
			m_sceneCtrl.Init(m_unitySceneLayer, m_curOldLevelInfo);
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_singleCopyInfo, m_curOldLevelInfo, flag);
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.UpdateSceneOverlay();
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void ActiveLayer(bool _1)
	{
		foreach (GameObject unitySceneRootObj in m_unitySceneLayer.UnitySceneRootObjs)
		{
			unitySceneRootObj.SetActiveSafely(_1);
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (_1 && unitySceneLayer != null)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
		}
	}

	private void OnLeaveBtnCb(UIControllerBase _1)
	{
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: false);
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				m_sceneCtrl.ClearSceneActor();
				Stop();
				WorldMapUtil.ShowScene();
				ReturnPrevUITask();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
		if (m_mainCtrl.m_sweepButton != null && m_mainCtrl.m_sweepButton.gameObject.activeSelf)
		{
			m_mainCtrl.SetSweepBtnActive(false, true);
		}
	}

	private void OnTeamBtnCb(UIControllerBase _1)
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OldRegion, m_curOldLevelInfo.ID))
		{
			UnchartedGroupInfo groupInfo = Singleton<UnchartedManager>.Instance.GetGroupInfo(GameFunctionType.GameFunctionType_OldRegionTeamBattle);
			TeamSelectUITask.StartTask(m_currIntent, groupInfo);
			Pause();
		}
	}

	private void OnEventEnter(UIControllerBase _1)
	{
		if (m_curOldLevelInfo == null)
		{
			return;
		}
		ConfigDataOldRegionLevelInfo info = m_curOldLevelInfo;
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024Oae(info.ID, _1: false, out _2))
		{
			WorldMapUtil.HanleEnterLevelError(_2);
		}
		else
		{
			if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OldRegion, info.ID))
			{
				return;
			}
			OldRegionSingleEnterNetTask oldRegionSingleEnterNetTask = new OldRegionSingleEnterNetTask(info.ID);
			oldRegionSingleEnterNetTask.EventOnStop += (Task task) =>
			{
				if (task is OldRegionSingleEnterNetTask oldRegionSingleEnterNetTask2)
				{
					if (oldRegionSingleEnterNetTask2.Result != 0)
					{
						WorldMapUtil.HanleEnterLevelError(oldRegionSingleEnterNetTask2.Result);
					}
					else
					{
						Singleton<BattleManager>.Instance.StartBattle(info.BattleSceneId, false, true);
					}
				}
			};
			oldRegionSingleEnterNetTask.Start();
		}
	}

	private void OnSecretStoryBtnCb(UIControllerBase _1)
	{
	}

	private void OnRankBtnCb(UIControllerBase _1)
	{
		OldAreaRankUITask.StartTask(RankingListType.RankingListType_OldRegionTeamTotal, m_currIntent);
		Pause();
	}

	private void OnSweepBtnCb(UIControllerBase _1)
	{
		Debug.Log("[OldRegionTeamUITask] Click SweepBtn");
		if (m_curOldLevelInfo == null)
		{
			return;
		}
		int iD = m_curOldLevelInfo.ID;
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OldRegion, iD))
		{
			if (!m_playerContext.GamePlayer._0024qae(iD, out var _2))
			{
				WorldMapUtil.HanleEnterLevelError(_2);
				return;
			}
			OldRegionSweepNetTask oldRegionSweepNetTask = new OldRegionSweepNetTask(iD);
			oldRegionSweepNetTask.EventOnStop += OnOldRegionSweepNetTaskEvent;
			oldRegionSweepNetTask.Start();
		}
	}

	private void OnOldRegionSweepNetTaskEvent(Task _1)
	{
		if (_1 is OldRegionSweepNetTask { IsNetworkError: false, Result: var result } oldRegionSweepNetTask)
		{
			if (result == 0)
			{
				List<BagItem> mergedRewards = oldRegionSweepNetTask.GetMergedRewards();
				if (!mergedRewards.IsNullOrEmpty())
				{
					ShowRewardUITask.StartUITask(mergedRewards);
				}
				StartUpdatePipeLine();
			}
			else
			{
				WorldMapUtil.HanleEnterLevelError(result);
			}
		}
		else
		{
			Debug.Log("[OldRegionTeamUITask] OldRegionSweepNetTask IsNetworkError!");
		}
	}

	private void InintFromIntent(UIIntentCustom _1)
	{
		m_singleCopyInfo = OldRegionUtils.GetOldRegionInfoByType(OldRegionCopyType.OldRegionCopyType_Team);
		if (m_singleCopyInfo.LevelList.Count != 0)
		{
			m_curOldLevelInfo = m_singleCopyInfo.m_levelInfo.get_Item(0);
		}
	}

	private void HandleUIAudioChange()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
	}
}
