using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public sealed class OldRegionSingleUITask(string p1) : UITask(typeof(OldRegionSingleUITask).Name)
{
	private OldRegionSingleUIController m_mainCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private OldRegionSingleSceneController m_sceneCtrl;

	private PlayerCurrencyUIController m_playerCurrency;

	private ConfigDataOldRegionCopyInfo m_singleCopyInfo;

	private ConfigDataOldRegionLevelInfo m_curOldLevelInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "OldRegionSingleUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/OldArenaPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "OldRegionSingleSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/ShenyuanWarScene/Maps/QiyuanGaodi_ABS/QiyuanGaodi.unity"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "OldRegionSingleUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OldRegionSingleUIController"),
			m_ctrlName = "OldRegionSingleUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "OldRegionSingleUILayer",
			m_attachPath = "./PlayerCurrency",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static OldRegionSingleUITask StartUITask(UIIntent p1, int p2 = 0, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(OldRegionSingleUITask).Name);
		uIIntentReturnable.SetParam("LevelId", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is OldRegionSingleUITask result))
		{
			Debug.LogError("start OldRegionSingleUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InintFromIntent(p1 as UIIntentCustom);
		WorldMapUtil.HideScene();
		HandleUIAudioChange();
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		ActiveLayer(p1: false);
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InintFromIntent(p1 as UIIntentCustom);
		ActiveLayer(p1: true);
		HandleUIAudioChange();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudioChange();
		return base.OnNewIntent(p1, p2);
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (ConfigDataOldRegionLevelInfo item in m_singleCopyInfo.m_levelInfo)
		{
			CollectSprite(m_assets, item.Icon);
		}
		return null;
	}

	protected override void StartLoadStaticRes()
	{
		if (!string.IsNullOrEmpty(m_singleCopyInfo.OpenedBgPath))
		{
			LayerDescArray[1].m_layerResPath = m_singleCopyInfo.OpenedBgPath;
		}
		base.StartLoadStaticRes();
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as OldRegionSingleUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBack += OnEventBack;
			m_mainCtrl.EventOnEnter += OnEventEnter;
			m_mainCtrl.EventOnRank += OnEventRankCb;
			m_mainCtrl.EventOnSelect += OnEventSelectCb;
			m_mainCtrl.SetButtonClickListener("m_medalGroup", OnAchCb);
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
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<OldRegionSingleSceneController>(m_unitySceneLayer.gameObject);
			m_sceneCtrl.Init(m_unitySceneLayer);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_singleCopyInfo, m_curOldLevelInfo);
		if (m_curOldLevelInfo != null)
		{
			m_sceneCtrl.UpdateInfo(m_curOldLevelInfo.ShowMonsters);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnEventBack()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			Stop();
			ReturnPrevUITask();
			WorldMapUtil.ShowScene();
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		});
	}

	private void OnEventEnter(ConfigDataOldRegionLevelInfo p1)
	{
		int p2 = 0;
		if (!m_playerContext.GamePlayer._0024Qbe(p1.ID, p2: false, out p2))
		{
			WorldMapUtil.HanleEnterLevelError(p2);
		}
		else
		{
			if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OldRegion, p1.ID))
			{
				return;
			}
			OldRegionSingleEnterNetTask oldRegionSingleEnterNetTask = new OldRegionSingleEnterNetTask(p1.ID);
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
						Singleton<BattleManager>.Instance.StartBattle(p1.BattleSceneId, p2: false, p3: true);
					}
				}
			};
			oldRegionSingleEnterNetTask.Start();
		}
	}

	private void OnEventRankCb()
	{
		OldAreaRankUITask.StartTask(RankingListType.RankingListType_OldRegionSingleTotal, m_currIntent);
		Pause();
	}

	private void OnEventSelectCb(ConfigDataOldRegionLevelInfo p1)
	{
		m_curOldLevelInfo = p1;
		if (m_curOldLevelInfo != null)
		{
			m_sceneCtrl.UpdateInfo(m_curOldLevelInfo.ShowMonsters);
		}
	}

	private void OnAchCb(UIControllerBase p1)
	{
		if (m_curOldLevelInfo != null && m_curOldLevelInfo.BattleSceneId != 0)
		{
			int battleSceneId = m_curOldLevelInfo.BattleSceneId;
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				AchievementUITask.Show(configDataBattleSceneInfo);
			}
		}
	}

	private void OnSweepBtnCb(UIControllerBase p1)
	{
		Debug.Log("[OldRegionSingleUITask] Click SweepBtn");
		if (m_curOldLevelInfo == null)
		{
			return;
		}
		int iD = m_curOldLevelInfo.ID;
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OldRegion, iD))
		{
			if (!m_playerContext.GamePlayer._0024sbe(iD, out var p2))
			{
				WorldMapUtil.HanleEnterLevelError(p2);
				return;
			}
			OldRegionSweepNetTask oldRegionSweepNetTask = new OldRegionSweepNetTask(iD);
			oldRegionSweepNetTask.EventOnStop += OnOldRegionSweepNetTaskEvent;
			oldRegionSweepNetTask.Start();
		}
	}

	private void OnOldRegionSweepNetTaskEvent(Task p1)
	{
		if (p1 is OldRegionSweepNetTask { IsNetworkError: false, Result: var result } oldRegionSweepNetTask)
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
			Debug.Log("[OldRegionSingleUITask] OldRegionSweepNetTask IsNetworkError!");
		}
	}

	private void InintFromIntent(UIIntentCustom p1)
	{
		m_singleCopyInfo = OldRegionUtils.GetOldRegionInfoByType(OldRegionCopyType.OldRegionCopyType_Single);
		int structParam = p1.GetStructParam<int>("LevelId");
		if (structParam != 0 && ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(structParam) != null)
		{
			m_curOldLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(structParam);
		}
		else if (m_singleCopyInfo.LevelList.Count != 0)
		{
			m_curOldLevelInfo = m_singleCopyInfo.m_levelInfo.get_Item(0);
		}
	}

	private void ActiveLayer(bool p1)
	{
		foreach (GameObject unitySceneRootObj in m_unitySceneLayer.UnitySceneRootObjs)
		{
			unitySceneRootObj.SetActiveSafely(p1);
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (p1 && unitySceneLayer != null)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
		}
	}

	private void HandleUIAudioChange()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
	}
}
