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

public sealed class OldRegionSingleUITask(string _1) : UITask(typeof(OldRegionSingleUITask).Name)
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

	public static OldRegionSingleUITask StartUITask(UIIntent _1, int _1 = 0, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(OldRegionSingleUITask).Name);
		uIIntentReturnable.SetParam("LevelId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is OldRegionSingleUITask result))
		{
			Debug.LogError("start OldRegionSingleUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InintFromIntent(_1 as UIIntentCustom);
		WorldMapUtil.HideScene();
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
		InintFromIntent(_1 as UIIntentCustom);
		ActiveLayer(_1: true);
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

	private void OnEventEnter(ConfigDataOldRegionLevelInfo _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024xUD(_1.ID, _1: false, out _2))
		{
			WorldMapUtil.HanleEnterLevelError(_2);
		}
		else
		{
			if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OldRegion, _1.ID))
			{
				return;
			}
			OldRegionSingleEnterNetTask oldRegionSingleEnterNetTask = new OldRegionSingleEnterNetTask(_1.ID);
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
						Singleton<BattleManager>.Instance.StartBattle(_1.BattleSceneId, false, true);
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

	private void OnEventSelectCb(ConfigDataOldRegionLevelInfo _1)
	{
		m_curOldLevelInfo = _1;
		if (m_curOldLevelInfo != null)
		{
			m_sceneCtrl.UpdateInfo(m_curOldLevelInfo.ShowMonsters);
		}
	}

	private void OnAchCb(UIControllerBase _1)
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

	private void OnSweepBtnCb(UIControllerBase _1)
	{
		Debug.Log("[OldRegionSingleUITask] Click SweepBtn");
		if (m_curOldLevelInfo == null)
		{
			return;
		}
		int iD = m_curOldLevelInfo.ID;
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OldRegion, iD))
		{
			if (!m_playerContext.GamePlayer._0024YUD(iD, out var _2))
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
			Debug.Log("[OldRegionSingleUITask] OldRegionSweepNetTask IsNetworkError!");
		}
	}

	private void InintFromIntent(UIIntentCustom _1)
	{
		m_singleCopyInfo = OldRegionUtils.GetOldRegionInfoByType(OldRegionCopyType.OldRegionCopyType_Single);
		int structParam = _1.GetStructParam<int>("LevelId");
		if (structParam != 0 && ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(structParam) != null)
		{
			m_curOldLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(structParam);
		}
		else if (m_singleCopyInfo.LevelList.Count != 0)
		{
			m_curOldLevelInfo = m_singleCopyInfo.m_levelInfo.get_Item(0);
		}
	}

	private void ActiveLayer(bool _1)
	{
		foreach (GameObject unitySceneRootObj in m_unitySceneLayer.UnitySceneRootObjs)
		{
			unitySceneRootObj.SetActiveSafely(_1);
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (_1 && unitySceneLayer != null)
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
