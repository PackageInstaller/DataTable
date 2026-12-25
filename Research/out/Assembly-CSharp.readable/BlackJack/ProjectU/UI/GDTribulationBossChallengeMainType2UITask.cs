using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeMainType2UITask(string p1) : UITask(typeof(GDTribulationBossChallengeMainType2UITask).Name)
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

	public static GDTribulationBossChallengeMainType2UITask StartUITask(UIIntent p1, int p2, int p3 = -1, Action p4 = null, Action<bool> p5 = null)
	{
		if (!GDTribulationMainUtil.CanEnterBossBattle(p2, p2: false))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(GDTribulationBossChallengeMainType2UITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		uIIntentReturnable.SetParam(ParamKey_OpenLevelId, p3);
		GDTribulationBossChallengeMainType2UITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4, p5) as GDTribulationBossChallengeMainType2UITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationBossChallengeMainType2UITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		if (!GDTribulationMainUtil.CanEnterBossBattle(m_entryId, p2: false))
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				ReturnPrevUITask();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}, FadeStyle.Black, 0f);
			return false;
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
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
		m_mainCtrl.UpdateFxState(p1: true, null);
		m_mainCtrl.ResetRankInfo(m_entryId);
		EnableUIInput(p1: false);
		UIProcess showOrCloseUIProcess = m_mainCtrl.GetShowOrCloseUIProcess(p1: true);
		if (showOrCloseUIProcess != null)
		{
			PlayUIProcess(showOrCloseUIProcess, p2: true, (UIProcess p1, bool p2) =>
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
		EnableUIInput(p1: true);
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
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_GDTribulationLS, m_entryId, (bool p1) =>
			{
				m_mainCtrl.UpdateRankInfo(m_entryId);
			}, p4: false);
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
		if (IsUIInputEnable && !Singleton<GuideManager>.Instance.isGuiding && !GDTribulationMainUtil.CanEnterBossBattle(m_entryId, p2: false))
		{
			UIManager.Instance.FindUITaskWithName(typeof(GDTribulationBossChallengeLevelUITask).Name)?.Stop();
			UIManager.Instance.FindUITaskWithName(typeof(GDTribulationAchievementUITask).Name)?.Stop();
			EnableUIInput(p1: false, p2: true);
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				EnableUIInput(p1: true, p2: true);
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

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationBossChallengeMainType2UITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Stop();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationBossChallengeMainType2UITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulationBossBattle);
	}

	private void OnRankButtonClick(UIControllerBase p1)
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

	private void OnRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationBossChallengeMainType2UITask.OnRewardButtonClick");
		GDTribulationAchievementUITask.StartUITask(m_currIntent, m_entryId);
	}

	private void OnLevelItemClick(int p1)
	{
		Debug.Log("GDTribulationBossChallengeMainType2UITask.OnLevelItemClick");
		GDTribulationBossChallengeLevelUITask.StartUITask(m_currIntent, m_entryId, p1, m_levelIdList, p5: false);
	}

	private void ExtraAction()
	{
		EnableUIInput(p1: false, p2: true);
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			EnableUIInput(p1: true, p2: true);
		}
		else if (GDTribulationMainUtil.GetMapFxChangeList(ConfigDataGDTribulationEntryInfo.GetBossChallengeFxGroupId(m_entryId)).Count > 0)
		{
			GDTribulationMainUtil.SetMapFxState(ConfigDataGDTribulationEntryInfo.GetBossChallengeFxGroupId(m_entryId));
			m_mainCtrl.UpdateFxState(p1: false, null);
		}
		else
		{
			GDTribulationMainUtil.SetMapFxState(ConfigDataGDTribulationEntryInfo.GetBossChallengeFxGroupId(m_entryId));
			EnableUIInput(p1: true, p2: true);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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

	private void OnResetAck(int p1)
	{
		StartUpdatePipeLine();
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
