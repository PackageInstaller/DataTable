using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeMainType2UITask(string _1) : UITask(typeof(GDTribulationBossChallengeMainType2UITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		FxUpdate
	}

	private static string ParamKey_EntryId = "EntryId";

	private static string ParamKey_OpenLevelId = "OpenLevelId";

	private float m_tickCounter;

	private int m_entryId;

	private int m_openLevel = -1;

	private List<int> m_levelIdList = new List<int>();

	private GDTribulationBossChallengeMainType2UIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationBossChallengeMainType2Type2UILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiUltimate03UIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationBossChallengeMainType2Type2UILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationBossChallengeMainType2UIController"),
			m_ctrlName = "GDTribulationBossChallengeMainType2UIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDTribulationBossChallengeMainType2UITask StartUITask(UIIntent _1, int _1, int _1 = -1, Action _1 = null, Action<bool> _1 = null)
	{
		if (!GDTribulationMainUtil.CanEnterBossBattle(_1, _1: false))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GDTribulationBossChallengeMainType2UITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		uIIntentReturnable.SetParam(ParamKey_OpenLevelId, _1);
		GDTribulationBossChallengeMainType2UITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) as GDTribulationBossChallengeMainType2UITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationBossChallengeMainType2UITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		if (!GDTribulationMainUtil.CanEnterBossBattle(m_entryId, _1: false))
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				ReturnPrevUITask();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}, FadeStyle.Black, 0f);
			return false;
		}
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_rankButton", null);
			m_mainCtrl.SetButtonClickListener("m_rewardButton", null);
			m_mainCtrl.SetButtonClickListener("m_rewardButton2", null);
			m_mainCtrl.EventOnLeveItemClick -= OnLevelItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationBossChallengeMainType2UIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rankButton", OnRankButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rewardButton", OnRewardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rewardButton2", OnRewardButtonClick);
			m_mainCtrl.EventOnLeveItemClick += OnLevelItemClick;
			GDTribulationMainUtil.InitRedPointComponent(m_entryId, m_mainCtrl.gameObject);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_levelIdList.Clear();
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		if (configDataGDTribulationEntryInfo.BossBattleLevelIds != null && configDataGDTribulationEntryInfo.BossBattleLevelIds.Count > 0)
		{
			m_levelIdList.AddRange(configDataGDTribulationEntryInfo.BossBattleLevelIds);
		}
		else
		{
			foreach (int leveld in configDataGDTribulationEntryInfo.Levelds)
			{
				if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld).LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
				{
					m_levelIdList.Add(leveld);
				}
			}
		}
		GDTribulationMainUtil.ResetMapFxState(ConfigDataGDTribulationEntryInfo.GetMapFxGroupId(m_entryId));
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_entryId);
		}
		GDTribulationMainUtil.UpdateRedPoint(m_entryId);
		m_mainCtrl.UpdatePanel(m_entryId, m_levelIdList, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_mainCtrl.UpdateFxState(_1: true, null);
		m_mainCtrl.ResetRankInfo(m_entryId);
		EnableUIInput(_1: false);
		UIProcess showOrCloseUIProcess = m_mainCtrl.GetShowOrCloseUIProcess(_1: true);
		if (showOrCloseUIProcess != null)
		{
			PlayUIProcess(showOrCloseUIProcess, _1: true, delegate
			{
				OnShowPanelStateFinished();
			});
		}
		else
		{
			OnShowPanelStateFinished();
		}
	}

	private void OnShowPanelStateFinished()
	{
		EnableUIInput(_1: true);
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(ParamKey_OpenLevelId, -1);
		}
		ExtraAction();
	}

	protected override void UpdateViewEnd()
	{
		base.PostUpdateView();
		if (!ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId).IsResident)
		{
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_GDTribulationLS, m_entryId, delegate
			{
				m_mainCtrl.UpdateRankInfo(m_entryId);
			}, _1: false);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_currPipeLineCtx.m_isRuning || !IsUIInputEnable)
		{
			return;
		}
		m_tickCounter -= Time.unscaledDeltaTime;
		if (!(m_tickCounter < 0f))
		{
			return;
		}
		m_tickCounter = 1f;
		if (IsUIInputEnable && !Singleton<GuideManager>.Instance.isGuiding && !GDTribulationMainUtil.CanEnterBossBattle(m_entryId, _1: false))
		{
			UIManager.Instance.FindUITaskWithName(typeof(GDTribulationBossChallengeLevelUITask).Name)?.Stop();
			UIManager.Instance.FindUITaskWithName(typeof(GDTribulationAchievementUITask).Name)?.Stop();
			EnableUIInput(false, true);
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				EnableUIInput(true, true);
				ReturnPrevUITask();
				Stop();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		}
		else if (m_mainCtrl != null && IsUIInputEnable && !Singleton<GuideManager>.Instance.isGuiding && !GDTribulationMainUtil.IsLoadingTaskActive() && GDTribulationMainUtil.GetMapFxChangeList(ConfigDataGDTribulationEntryInfo.GetBossChallengeFxGroupId(m_entryId)).Count > 0)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.FxUpdate);
			StartUpdatePipeLine();
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("GDTribulationBossChallengeMainType2UITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Stop();
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("GDTribulationBossChallengeMainType2UITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulationBossBattle);
	}

	private void OnRankButtonClick(UIControllerBase _1)
	{
		Debug.Log("GDTribulationBossChallengeMainType2UITask.OnRankButtonClick");
		GDTribulationRankUITask.StartTask(m_entryId, m_currIntent, null, (bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
		});
	}

	private void OnRewardButtonClick(UIControllerBase _1)
	{
		Debug.Log("GDTribulationBossChallengeMainType2UITask.OnRewardButtonClick");
		GDTribulationAchievementUITask.StartUITask(m_currIntent, m_entryId);
	}

	private void OnLevelItemClick(int _1)
	{
		Debug.Log("GDTribulationBossChallengeMainType2UITask.OnLevelItemClick");
		GDTribulationBossChallengeLevelUITask.StartUITask(m_currIntent, m_entryId, _1, m_levelIdList, _1: false);
	}

	private void ExtraAction()
	{
		EnableUIInput(false, true);
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			EnableUIInput(true, true);
		}
		else if (GDTribulationMainUtil.GetMapFxChangeList(ConfigDataGDTribulationEntryInfo.GetBossChallengeFxGroupId(m_entryId)).Count > 0)
		{
			GDTribulationMainUtil.SetMapFxState(ConfigDataGDTribulationEntryInfo.GetBossChallengeFxGroupId(m_entryId));
			m_mainCtrl.UpdateFxState(_1: false, null);
		}
		else
		{
			GDTribulationMainUtil.SetMapFxState(ConfigDataGDTribulationEntryInfo.GetBossChallengeFxGroupId(m_entryId));
			EnableUIInput(true, true);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_openLevel = uIIntentCustom.GetStructParam<int>(ParamKey_OpenLevelId);
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
			m_layerDescArray[0].m_layerResPath = configDataGDTribulationEntryInfo.BossMapResPath;
		}
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnGDTribulationBattleRecordResetAck += OnResetAck;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnGDTribulationBattleRecordResetAck -= OnResetAck;
	}

	private void OnResetAck(int _1)
	{
		StartUpdatePipeLine();
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
