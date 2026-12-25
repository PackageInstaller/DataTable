using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMainType2UITask(string p1) : UITask(typeof(GDTribulationMainType2UITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		ShowLevelDesc,
		ShowLevelAchievement,
		SelectNextLevel,
		RefreshMap,
		TriggerExtraAction
	}

	private static string ParamKey_EntryId = "EntryId";

	private static string ParamKey_LevelFromBattle = "levelFromBattle";

	private GDTribulationMainType2UIController m_mainCtrl;

	private RankingListInfo m_rankInfo;

	protected int m_entryId;

	private int m_curSelectLevelId;

	private int m_curLevelId;

	private int m_nextLevelId;

	private float m_tickCounter;

	private int m_levelFromBattleId;

	private int m_activityId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationMainType2UILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationMainType2UILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationMainType2UIController"),
			m_ctrlName = "GDTribulationMainType2UIController"
		}
	};

	public int EntryId => m_entryId;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDTribulationMainType2UITask StartUITask(UIIntent p1, int p2, int p3 = 0, Action<bool> p4 = null)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p2);
		if (configDataGDTribulationEntryInfo == null)
		{
			return null;
		}
		if (!GDTribulationMainUtil.IsFuncOpen(p2, p2: true))
		{
			return null;
		}
		if (UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainType2UITask).Name) is GDTribulationMainType2UITask gDTribulationMainType2UITask && gDTribulationMainType2UITask.EntryId != p2)
		{
			gDTribulationMainType2UITask.Stop();
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(configDataGDTribulationEntryInfo.ESType);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(GDTribulationMainType2UITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		uIIntentReturnable.SetParam(ParamKey_LevelFromBattle, p3);
		GDTribulationMainType2UITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4) as GDTribulationMainType2UITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationMainType2UITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		if (!GDTribulationMainUtil.IsFuncOpen(m_entryId))
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				ReturnPrevUITask();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}, FadeStyle.Black, 0f);
			return false;
		}
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		if (!GDTribulationMainUtil.IsFuncOpen(m_entryId))
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				ReturnPrevUITask();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}, FadeStyle.Black, 0f);
			return false;
		}
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_setOutButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", null);
			m_mainCtrl.SetButtonClickListener("m_faBaoButton", null);
			m_mainCtrl.SetButtonClickListener("m_startPointButton", null);
			m_mainCtrl.SetButtonClickListener("m_residentRewardBtn", null);
			m_mainCtrl.EventOnPathPointClick -= OnPathPointClick;
			m_mainCtrl.EventOnStartPointClick -= OnStartPointClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationMainType2UIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_setOutButton", OnSetOutButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorBtnClick);
			m_mainCtrl.SetButtonClickListener("m_faBaoButton", OnFaBaoButtonClick);
			m_mainCtrl.SetButtonClickListener("m_startPointButton", OnStartPointClick);
			m_mainCtrl.SetButtonClickListener("m_residentRewardBtn", OnResidentRewardButtonClick);
			m_mainCtrl.EventOnPathPointClick += OnPathPointClick;
			m_mainCtrl.EventOnStartPointClick += OnStartPointClick;
			m_mainCtrl.ActionOnJump2Activity = OnJump2ActivityBtnClick;
			GDTribulationMainUtil.InitRedPointComponent(m_entryId, m_mainCtrl.gameObject);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
			m_activityId = configDataGDTribulationEntryInfo.ActivityID;
			m_curLevelId = 0;
			m_nextLevelId = int.MaxValue;
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = null;
			foreach (int leveld in configDataGDTribulationEntryInfo.Levelds)
			{
				ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld);
				if (configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
				{
					continue;
				}
				if (configDataGDTribulationLevelInfo == null && configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
				{
					configDataGDTribulationLevelInfo = configDataGDTribulationLevelInfo2;
				}
				if (GDTribulationMainUtil.IsLevelPass(m_entryId, leveld))
				{
					ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curLevelId);
					if (m_curLevelId < leveld && (configDataGDTribulationLevelInfo3 == null || configDataGDTribulationLevelInfo3.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle))
					{
						m_curLevelId = leveld;
					}
				}
				else
				{
					ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo4 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_nextLevelId);
					if (leveld < m_nextLevelId && (configDataGDTribulationLevelInfo4 == null || configDataGDTribulationLevelInfo4.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle))
					{
						m_nextLevelId = leveld;
					}
				}
			}
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo5 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curLevelId);
			if (configDataGDTribulationLevelInfo5 != null && configDataGDTribulationLevelInfo5.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle && configDataGDTribulationLevelInfo != null)
			{
				m_curLevelId = configDataGDTribulationLevelInfo.ID;
				m_nextLevelId = int.MaxValue;
			}
			m_curSelectLevelId = ((m_levelFromBattleId != 0) ? m_levelFromBattleId : m_curLevelId);
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
			if (iLBOperationalActivityBase != null && ConfigDataGDTribulationChallengeInfo.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024eke(), out var value))
			{
				string p = RankingListHelper._0024Elb(RankingListType.RankingListType_GDTribulationChallengeLS2, value.JoinLevelId);
				m_rankInfo = GameStaticVar.gamePlayer._0024NaD(p);
			}
			GDTribulationMainUtil.ResetMapFxState(ConfigDataGDTribulationEntryInfo.GetMapFxGroupId(m_entryId));
		}
		m_tickCounter = 1f;
	}

	protected override void PostOnLoadAllResCompleted()
	{
		m_mainCtrl.CreateMap(m_entryId);
		base.PostOnLoadAllResCompleted();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshMap))
		{
			m_mainCtrl.UpdateMap(m_curSelectLevelId, m_nextLevelId, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		}
		m_mainCtrl.RefreshEventPoint(m_nextLevelId);
		m_mainCtrl.UpdatePanel(m_entryId, m_curSelectLevelId, m_activityId, m_rankInfo);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowLevelDesc))
		{
			OpenLevelDesc();
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			EnableUIInput(p1: false);
			m_mainCtrl.m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
			{
				EnableUIInput(p1: true);
				ExtraAction();
				Singleton<EventManager>.Instance._0024cOb(EventID.CustomGameGuideTrigger, GameFunctionType.GameFunctionType_GDTribulation, 0);
			});
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TriggerExtraAction))
		{
			ExtraAction();
		}
		GDTribulationMainUtil.UpdateRedPoint(m_entryId);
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
		if (IsUIInputEnable && !Singleton<GuideManager>.Instance.isGuiding && !GDTribulationMainUtil.IsFuncOpen(m_entryId))
		{
			UIManager.Instance.FindUITaskWithName(typeof(GDBattlePushInfoUITask).Name)?.Pause();
			UIManager.Instance.FindUITaskWithName(typeof(GDChallengeBattleUITask).Name)?.Pause();
			EnableUIInput(p1: false, p2: true);
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				EnableUIInput(p1: true, p2: true);
				ReturnPrevUITask();
				Stop();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		}
		else if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateFaBaoDynamicInfo(m_entryId);
			if (IsUIInputEnable && !Singleton<GuideManager>.Instance.isGuiding && !GDTribulationMainUtil.IsLoadingTaskActive() && GDTribulationMainUtil.GetMapFxChangeList(ConfigDataGDTribulationEntryInfo.GetMapFxGroupId(m_entryId)).Count > 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshMap);
				EnablePipelineStateMask(PipeLineStateMaskType.TriggerExtraAction);
				StartUpdatePipeLine();
			}
		}
	}

	private void OnResidentRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainUITask.OnResidentRewardButtonClick");
		GDTribulationResidentRewardUITask.StartUITask(m_entryId, m_currIntent);
	}

	private void OnStartPointClick(UIControllerBase p1)
	{
		OnStartPointClick();
	}

	private void OnStartPointClick()
	{
		Debug.Log("GDTribulationMainType2UITask.OnStartPointClick");
		if (GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			GDTribulationSpListUITask.StartUITask(m_entryId, m_currIntent);
		}
	}

	private void OnPathPointClick(int p1)
	{
		Debug.Log("GDTribulationMainType2UITask.OnPathPointClick");
		if (p1 == m_curSelectLevelId)
		{
			OpenLevelDesc();
			return;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curLevelId);
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(p1);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p1);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo2 == null)
		{
			if (p1 != m_nextLevelId || m_nextLevelId != int.MaxValue)
			{
				return;
			}
			if (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle)
			{
				GDTribulationLevelInfo gDTribulationLevelInfo2 = GDTribulationMainUtil.GetGDTribulationLevelInfo(m_curLevelId);
				int p2 = configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Max((GDChallengeLevelInfo gDChallengeLevelInfo) => gDChallengeLevelInfo.Diff);
				if (gDTribulationLevelInfo2 != null && gDTribulationLevelInfo2._0024Gjb(p2))
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTLevelCompTip);
				}
				else
				{
					OpenLevelDesc();
				}
			}
			else if (m_curSelectLevelId == m_curLevelId)
			{
				OpenLevelDesc();
			}
			else
			{
				m_curSelectLevelId = m_curLevelId;
				m_mainCtrl.SetLevelSelect(m_curLevelId, () =>
				{
					EnablePipelineStateMask(PipeLineStateMaskType.ShowLevelDesc);
					StartUpdatePipeLine();
				});
			}
		}
		else if (configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
		{
			GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_entryId, p1);
			gDBattleStartNetTask.EventOnStop += (Task task) =>
			{
				if (task is GDBattleStartNetTask { IsNetworkError: false } gDBattleStartNetTask2)
				{
					if (gDBattleStartNetTask2.Result != 0)
					{
						TipWindowUITask.ShowTipWindow(gDBattleStartNetTask2.Result, TipWindowUITask.TipType.Normal);
					}
					else
					{
						List<BagItem> rewards = gDBattleStartNetTask2.Rewards;
						DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataGDTribulationDialogInfo(p1).DialogId, DialogCallType.Normal, (int num) =>
						{
							if (rewards != null && rewards.Count > 0)
							{
								ShowRewardUITask.StartUITask(rewards);
							}
						});
						StartUpdatePipeLine();
					}
				}
			};
			gDBattleStartNetTask.Start();
		}
		else
		{
			if (p1 > m_nextLevelId)
			{
				return;
			}
			if (p1 == m_nextLevelId && !GDTribulationMainUtil.IsLevelTimeUnlock(m_entryId, p1))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTLevelTimeLockTIp);
				return;
			}
			m_curSelectLevelId = p1;
			m_mainCtrl.SetLevelSelect(p1, () =>
			{
				EnablePipelineStateMask(PipeLineStateMaskType.ShowLevelDesc);
				StartUpdatePipeLine();
			});
		}
	}

	private void OnSetOutButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType2UITask.OnSetOutButtonClick");
		OnPathPointClick(m_nextLevelId);
	}

	private void OnFaBaoButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType2UITask.OnFaBaoButtonClick");
		GDTribulationFaBaoDevelopUITask.StartUITask(m_entryId, m_currIntent);
		Pause();
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType2UITask.OnEquipSeparatorBtnClick");
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		if (configDataGDTribulationEntryInfo == null)
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(configDataGDTribulationEntryInfo.ESType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType2UITask.OnBackButtonClick");
		ReturnPrevUITask((bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType2UITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulation);
	}

	private void OnJump2ActivityBtnClick()
	{
		Debug.Log("GDTribulationMainType2UITask.OnJump2ActivityBtnClick");
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			OperateActivityUITask.StartTask(CurrentIntent, iLBOperationalActivityBase, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(OperateActivityUITask));
				Stop();
			});
		}
	}

	private void ExtraAction(int p1 = 0)
	{
		EnableUIInput(p1: false, p2: true);
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			EnableUIInput(p1: true, p2: true);
			return;
		}
		if (p1 <= 0)
		{
			p1 = 1;
			if (GDTribulationMainUtil.GetMapFxChangeList(ConfigDataGDTribulationEntryInfo.GetMapFxGroupId(m_entryId)).Count > 0)
			{
				GDTribulationMainUtil.SetMapFxState(ConfigDataGDTribulationEntryInfo.GetMapFxGroupId(m_entryId));
				m_mainCtrl.UpdateFxState(() =>
				{
					ExtraAction(p1);
				});
				return;
			}
			GDTribulationMainUtil.SetMapFxState(ConfigDataGDTribulationEntryInfo.GetMapFxGroupId(m_entryId));
		}
		EnableUIInput(p1: true, p2: true);
	}

	private void OnEventMoveToLevel(int p1)
	{
		Debug.Log("GDTribulationMainType2UITask.OnEventMoveToLevel");
		OnPathPointClick(p1);
	}

	private void OnEventMoveToLevelAndCheckAchievement(int p1)
	{
		Debug.Log("GDTribulationMainType2UITask.OnEventMoveToLevelAndCheckAchievement");
		EnablePipelineStateMask(PipeLineStateMaskType.ShowLevelAchievement);
		OnPathPointClick(p1);
	}

	private void OnRefreshSpInfo()
	{
		Debug.Log("GDTribulationMainType2UITask.OnRefreshSpInfo");
		if (State == TaskState.Running && m_mainCtrl != null)
		{
			m_mainCtrl.UpdateSpInfo(m_nextLevelId);
		}
	}

	private void OpenLevelDesc()
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curSelectLevelId);
		if (configDataGDTribulationLevelInfo == null)
		{
			return;
		}
		bool flag = IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowLevelAchievement);
		Action<bool> action = (bool p1) =>
		{
			if (p1)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.GDTribulation_CheckAchievement);
			}
		};
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_NormalBattle)
		{
			GDBattlePushInfoUITask.StartTask(m_curSelectLevelId, flag ? action : null);
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			GDChallengeBattleUITask.StartTask(m_curSelectLevelId, flag ? action : null);
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			GDTribulationBossChallengeMainType2UITask.StartUITask(m_currIntent, m_entryId, -1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(GDTribulationBossChallengeMainType2UITask));
				Pause();
			});
		}
		ClearPipelineStateMask(PipeLineStateMaskType.ShowLevelAchievement);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_levelFromBattleId = uIIntentCustom.GetStructParam<int>(ParamKey_LevelFromBattle);
			uIIntentCustom.SetParam(ParamKey_LevelFromBattle, 0);
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
			m_layerDescArray[0].m_layerResPath = configDataGDTribulationEntryInfo.MapResPath;
		}
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.GDTribulation_MoveToLevel, OnEventMoveToLevel);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.GDTribulation_MoveToLevelAndCheckAchievement, OnEventMoveToLevelAndCheckAchievement);
		Singleton<EventManager>.Instance._0024wob(EventID.GDTribulation_RefreshSpInfo, OnRefreshSpInfo);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GDTribulation_MoveToLevel, OnEventMoveToLevel);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GDTribulation_MoveToLevelAndCheckAchievement, OnEventMoveToLevelAndCheckAchievement);
		Singleton<EventManager>.Instance._0024Yob(EventID.GDTribulation_RefreshSpInfo, OnRefreshSpInfo);
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	protected void ClearPipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().ClearUpdateMask((int)p1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QinSe");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
