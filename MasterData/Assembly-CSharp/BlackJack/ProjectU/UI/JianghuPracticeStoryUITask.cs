using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeStoryUITask(string _1) : UITask(_1)
{
	protected enum PipeLineStateMaskType
	{
		SwitchMode,
		ShowLevelDesc,
		HideLevelDesc,
		SelectNextLevel,
		ChangeStory
	}

	private JianghuPracticeStoryUIController m_mainCtrl;

	protected int m_storyId;

	private int m_curSelectLevelId;

	private int m_curLevelId;

	private int m_nextLevelId;

	protected int m_faBaoEnergyActivityId;

	private float m_tickCounter;

	protected CliqueChallengeMode m_mode = CliqueChallengeMode.CliqueChallengeMode_Normal;

	protected const string ParamKey_StoryId = "StoryId";

	protected const string ParamKey_CliqueChallengeMode = "CliqueChallengeMode";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JianghuPraticeStoryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JiangHuCompetitionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuPraticeStoryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JianghuPracticeStoryUIController"),
			m_ctrlName = "JianghuPracticeStoryUIController"
		}
	};

	public static string TaskName = "JianghuPracticeStoryUITask";

	protected virtual string DefaultUIPrefabPath => "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JiangHuCompetitionUIPrefab.prefab";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UITaskBase StartUITask(UIIntent _1, int _1, CliqueChallengeMode _1 = CliqueChallengeMode.CliqueChallengeMode_Normal, Action _1 = null)
	{
		if (_1 == CliqueChallengeMode.CliqueChallengeMode_Challenge && !JianghuPracticeUtil.HasChallengeMode(_1))
		{
			_1 = CliqueChallengeMode.CliqueChallengeMode_Normal;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("StoryId", _1);
		uIIntentReturnable.SetParam("CliqueChallengeMode", _1);
		JianghuPracticeStoryUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as JianghuPracticeStoryUITask;
		if (obj == null)
		{
			Debug.LogError("JianghuPracticeStoryUITask.StartUITask start fail");
		}
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1);
		if (configDataCliqueChallengeCliqueInfo.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorWrapper.SendEnterEquipSeparator(configDataCliqueChallengeCliqueInfo.EquipSeparatorType);
		}
		return obj;
	}

	public RectTransform GetPathPoint(int _1)
	{
		if (m_mainCtrl == null)
		{
			return null;
		}
		return m_mainCtrl.GetPathPoint(_1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ClearMoveState();
		}
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ClearMoveState();
		}
		base.OnPause();
		Stop();
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_eventButton", null);
			m_mainCtrl.SetButtonClickListener("m_challengeButton", null);
			m_mainCtrl.SetButtonClickListener("m_rankButton", null);
			m_mainCtrl.SetButtonClickListener("m_eventDetailButton", null);
			m_mainCtrl.SetButtonClickListener("m_normalLevelButton", null);
			m_mainCtrl.SetButtonClickListener("m_challengeLevelButton", null);
			m_mainCtrl.SetButtonClickListener("m_reChallengeButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", null);
			m_mainCtrl.SetButtonClickListener("m_faBaoEnergyDetailButton", null);
			m_mainCtrl.EventOnDescButtonClick -= OnDescButtonClick;
			m_mainCtrl.EventOnPathPointClick -= OnPathPointClick;
			m_mainCtrl.EventOnAchievementButtonClick -= OnAchievementButtonClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JianghuPracticeStoryUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_eventButton", OnEventButtonClick);
			m_mainCtrl.SetButtonClickListener("m_challengeButton", OnChallengeButtonClick);
			m_mainCtrl.m_rankButton.AddClickListener(OnRankButtonClick);
			m_mainCtrl.m_juHuaRankBtn.AddClickListener(OnFuNengRankButtonClick);
			m_mainCtrl.m_eventDetailButton.AddClickListener(OnEventDetailButtonClick);
			m_mainCtrl.SetButtonClickListener("m_normalLevelButton", OnNormalLevelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_challengeLevelButton", OnChallengeLevelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_reChallengeButton", OnChallengeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorBtnClick);
			m_mainCtrl.SetButtonClickListener("m_faBaoEnergyDetailButton", OnFaBaoEnergyDetailButtonClick);
			m_mainCtrl.EventOnDescButtonClick += OnDescButtonClick;
			m_mainCtrl.EventOnPathPointClick += OnPathPointClick;
			m_mainCtrl.EventOnAchievementButtonClick += OnAchievementButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_nextLevelId = JianghuPracticeUtil.GetNextLevelId(m_storyId, m_mode);
		m_curLevelId = JianghuPracticeUtil.GetCurStoryLevelId(m_storyId, m_mode);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchMode))
		{
			m_curSelectLevelId = ((!JianghuPracticeUtil.IsPassedEvent(m_curLevelId)) ? m_curLevelId : m_nextLevelId);
			EnablePipelineStateMask(PipeLineStateMaskType.ShowLevelDesc);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SelectNextLevel))
		{
			m_curSelectLevelId = m_nextLevelId;
		}
		m_faBaoEnergyActivityId = GetFaBaoEnergyActivityId();
		m_tickCounter = 1f;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(m_storyId);
		list.Add(configDataCliqueChallengeCliqueInfo.MapPath);
		list.Add(configDataCliqueChallengeCliqueInfo.BgResPath);
		list.Add(configDataCliqueChallengeCliqueInfo.ChallengeBgResPath);
		return list;
	}

	protected override void PostOnLoadAllResCompleted()
	{
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(m_storyId);
		m_mainCtrl.CreateMap(configDataCliqueChallengeCliqueInfo.MapPath, configDataCliqueChallengeCliqueInfo.BgResPath, configDataCliqueChallengeCliqueInfo.ChallengeBgResPath);
		base.PostOnLoadAllResCompleted();
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_mode, m_storyId, m_curSelectLevelId);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchMode))
		{
			m_mainCtrl.UpdateMap(m_mode, m_curLevelId, m_nextLevelId);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowLevelDesc))
		{
			m_mainCtrl.SetPathPointSelect(m_mode, m_curSelectLevelId);
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.HideLevelDesc))
		{
			m_mainCtrl.SetPathPointSelect(m_mode, 0);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_tickCounter -= Time.unscaledDeltaTime;
		if (m_mainCtrl != null && State == TaskState.Running && !m_currPipeLineCtx.m_isRuning && m_tickCounter <= 0f)
		{
			if (GetFaBaoEnergyActivityId() != m_faBaoEnergyActivityId)
			{
				StartUpdatePipeLine();
			}
			m_mainCtrl.UpdateFaBaoEnergyActivityInfo(m_mode, m_storyId);
		}
	}

	private void OnFaBaoEnergyDetailButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeStoryUITask.OnFaBaoEnergyDetailButtonClick");
		int num = 0;
		if (m_faBaoEnergyActivityId != 0)
		{
			num = JianghuPracticeUtil.GetFaBaoEnergyIdByStoryId(m_mode, m_storyId);
		}
		JianghuFaBaoEnergyTipUITask.StartUITask(num, m_mainCtrl.m_faBaoEnergyRoot.gameObject, 1);
	}

	private void OnAchievementButtonClick()
	{
		Debug.Log("JianghuPracticeStoryUITask.OnAchievementButtonClick");
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(m_curSelectLevelId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataCliqueChallengeLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			AchievementUITask.Show(configDataBattleSceneInfo);
		}
	}

	private void OnPathPointClick(int _1)
	{
		Debug.Log("JianghuPracticeStoryUITask.OnPathPointClick");
		if (_1 == m_curSelectLevelId)
		{
			m_mainCtrl.SetPathPointSelect(m_mode, m_curSelectLevelId);
			return;
		}
		if (_1 > m_nextLevelId || _1 == m_curSelectLevelId)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JianghuChallengeTip1);
			return;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (GameStaticVar.playerContext.GetCurrServerTime() < configDataCliqueChallengeLevelInfo.StartTime)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ChasmTimeUnlock), UIUtility.TimeSpanToString(configDataCliqueChallengeLevelInfo.StartTime - GameStaticVar.playerContext.GetCurrServerTime())));
			return;
		}
		m_curSelectLevelId = _1;
		m_mainCtrl.SetPathPointSelect(m_mode, 0);
		m_mainCtrl.PlayActorMove(_1, () =>
		{
			EnablePipelineStateMask(PipeLineStateMaskType.ShowLevelDesc);
			StartUpdatePipeLine();
		});
	}

	private void OnChallengeLevelButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeStoryUITask.OnChallengeLevelButtonClick");
		SwitchMode(CliqueChallengeMode.CliqueChallengeMode_Challenge);
	}

	private void OnNormalLevelButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeStoryUITask.OnNormalLevelButtonClick");
		SwitchMode(CliqueChallengeMode.CliqueChallengeMode_Normal);
	}

	private void OnEventDetailButtonClick()
	{
		Debug.Log("JianghuPracticeStoryUITask.OnEventDetailButtonClick");
		JianghuPracticeEventEditUITask.StartUITask(m_currIntent, (CliqueChallengeCliqueType)m_storyId);
	}

	private void OnRankButtonClick()
	{
		Debug.Log("JianghuPracticeStoryUITask.OnRankButtonClick");
		if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(m_storyId).RankType == RankingListType.RankingListType_None)
		{
			return;
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("StoryId", m_storyId);
			uIIntentCustom.SetParam("CliqueChallengeMode", m_mode);
		}
		NewBossChallengeRankUITask.StartJianghuRankUITask(m_currIntent, m_storyId, null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnFuNengRankButtonClick()
	{
		Debug.Log("JianghuPracticeStoryUITask.OnFuNengRankButtonClick");
		if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(m_storyId).RankType == RankingListType.RankingListType_None)
		{
			return;
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("StoryId", m_storyId);
			uIIntentCustom.SetParam("CliqueChallengeMode", m_mode);
		}
		NewBossChallengeRankUITask.StartJianghuFuNengRankUITask(m_currIntent, m_storyId, null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnEventButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeStoryUITask.OnEventButtonClick");
		if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(m_curSelectLevelId).LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent || JianghuPracticeUtil.IsLevelPass(m_curSelectLevelId))
		{
			return;
		}
		JianghuPracticeEventDetailUITask jianghuPracticeEventDetailUITask = JianghuPracticeEventDetailUITask.StartUITask(m_curSelectLevelId);
		if (jianghuPracticeEventDetailUITask != null)
		{
			jianghuPracticeEventDetailUITask.EventOnDelegateOrSkip += delegate
			{
				EnablePipelineStateMask(PipeLineStateMaskType.ShowLevelDesc);
				EnablePipelineStateMask(PipeLineStateMaskType.SelectNextLevel);
				StartUpdatePipeLine();
			};
		}
	}

	private void OnChallengeButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeStoryUITask.OnChallengeButtonClick");
		ConfigDataCliqueChallengeLevelInfo levelConfig = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(m_curSelectLevelId);
		if ((levelConfig.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_NormalBattle && levelConfig.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle) || (levelConfig.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle && !JianghuPracticeUtil.IsChallengeModeUnlock(m_storyId, _1: true)))
		{
			return;
		}
		JianghuStartBattleNetTask jianghuStartBattleNetTask = new JianghuStartBattleNetTask(levelConfig.ID);
		jianghuStartBattleNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is JianghuStartBattleNetTask jianghuStartBattleNetTask2))
			{
				Debug.LogError($"JianghuStartBattleNetTask networkError {task.GetType().Name}");
			}
			else if (jianghuStartBattleNetTask2.Result != 0)
			{
				if (jianghuStartBattleNetTask2.Result == 2006)
				{
					int num = 0;
					foreach (ConditionInfo item in levelConfig.UnlockCond)
					{
						if (item.CondType == ConditionType.ConditionType_PlayerLevel)
						{
							num = item.P1;
						}
					}
					if (num != 0)
					{
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_JianghuLevelNotEnough), num));
						return;
					}
				}
				WorldMapUtil.HanleEnterLevelError(jianghuStartBattleNetTask2.Result);
			}
			else
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(levelConfig.DialogBeforBattleeId);
				Singleton<HappeningManager>.Instance.StartBattleHappening((levelConfig.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle) ? BattleType.BattleType_CliqueChallengeChallenge : BattleType.BattleType_CliqueChallengeNormal, levelConfig.BattleSceneId, configDataDialogueInfo);
			}
		};
		jianghuStartBattleNetTask.Start();
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeStoryUITask.OnEquipSeparatorBtnClick");
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(m_storyId);
		if (configDataCliqueChallengeCliqueInfo.EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(configDataCliqueChallengeCliqueInfo.EquipSeparatorType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	protected virtual void OnDescButtonClick()
	{
		Debug.Log("JianghuPracticeStoryUITask.OnDescButtonClick");
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(m_storyId);
		if (configDataCliqueChallengeCliqueInfo != null)
		{
			FunctionDescUITask.StartTask(configDataCliqueChallengeCliqueInfo.UnlockFuncType);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JianghuPracticeStoryUITask.OnBackButtonClick");
		ReturnPrevUITask();
		Pause();
	}

	protected virtual int GetFaBaoEnergyActivityId()
	{
		return JianghuPracticeUtil.GetFaBaoEnergyActivityId(m_mode, m_storyId);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_storyId = uIIntentCustom.GetStructParam<int>("StoryId");
			m_mode = uIIntentCustom.GetStructParam<CliqueChallengeMode>("CliqueChallengeMode");
		}
		EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
		EnablePipelineStateMask(PipeLineStateMaskType.HideLevelDesc);
		if (m_mainCtrl != null)
		{
			m_mainCtrl.HideBG();
		}
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(m_storyId);
		string layerResPath = DefaultUIPrefabPath;
		if (configDataCliqueChallengeCliqueInfo != null && !string.IsNullOrEmpty(configDataCliqueChallengeCliqueInfo.UIPrefabPath))
		{
			layerResPath = configDataCliqueChallengeCliqueInfo.UIPrefabPath;
		}
		LayerDescArray[0].m_layerResPath = layerResPath;
	}

	private void SwitchMode(CliqueChallengeMode _1, bool _1 = false)
	{
		if ((m_mode != _1 || _1) && (_1 != CliqueChallengeMode.CliqueChallengeMode_Challenge || (JianghuPracticeUtil.HasChallengeMode(m_storyId) && JianghuPracticeUtil.IsChallengeModeUnlock(m_storyId, _1: true))))
		{
			m_mode = _1;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.ClearMoveState();
			}
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
			EnablePipelineStateMask(PipeLineStateMaskType.HideLevelDesc);
			StartUpdatePipeLine();
		}
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlaySoundIndependently("BGM_LowerBGM_5");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_ShiLunGong");
	}
}
