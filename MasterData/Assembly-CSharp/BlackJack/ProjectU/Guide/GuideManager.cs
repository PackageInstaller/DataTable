using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

public class GuideManager : Singleton<GuideManager>
{
	private List<GuideGroupInfo> m_groupList = new List<GuideGroupInfo>();

	private List<GuideTrigger> m_guideTriggerList = new List<GuideTrigger>();

	private Dictionary<string, GuideObjectBinder> m_binderMap = new Dictionary<string, GuideObjectBinder>();

	private Dictionary<int, GameObject> m_effectMap = new Dictionary<int, GameObject>();

	private List<GuideGroupProcesser> m_processerList = new List<GuideGroupProcesser>();

	private List<int> m_superBranchIdList = new List<int>();

	private List<int> m_completeGroupIdList = new List<int>();

	private bool m_inputState = true;

	private bool m_isBlockEnableInput;

	private bool m_isUiEnabled = true;

	private bool m_isUiEnableDirty;

	private bool m_canTriggerCampGuideFromBattle;

	private bool m_disableTriggerCampGuide;

	private bool m_canTriggerNextGuide = true;

	private static List<GuideTrigger> m_tempGuideTriggerList = new List<GuideTrigger>();

	private static List<GuideGroupProcesser> m_tempProcesserList = new List<GuideGroupProcesser>();

	public bool isGuiding => m_processerList.Count > 0;

	public bool isGuidingAction
	{
		get
		{
			for (int i = 0; i < m_processerList.Count; i++)
			{
				if (m_processerList.get_Item(i).isRunningAction)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool isGuidingClickAction
	{
		get
		{
			for (int i = 0; i < m_processerList.Count; i++)
			{
				GuideGroupProcesser guideGroupProcesser = m_processerList.get_Item(i);
				if (guideGroupProcesser.isRunningAction && guideGroupProcesser.curAction is GuideActionClickBase)
				{
					return true;
				}
			}
			return false;
		}
	}

	public List<int> superBranchIdList => m_superBranchIdList;

	public List<GuideGroupInfo> guideGroupList => m_groupList;

	protected override void Init()
	{
		base.Init();
		InitGroupMap();
		RegisterListener();
		RegisterAllGroupFirstStep();
	}

	private void InitGroupMap()
	{
		foreach (KeyValuePair<int, ConfigDataUserGuideGroup> item in ConfigDataLoader.Instance.GetAllConfigDataUserGuideGroup())
		{
			GuideGroupInfo guideGroupInfo = new GuideGroupInfo(item.Value);
			if (CheckStepGroupComplete(guideGroupInfo, p2: true))
			{
				m_completeGroupIdList.Add(guideGroupInfo.id);
			}
			if (item.Value.FuncType == UserGuideGroupFuncType.UserGuideGroupFuncType_SuperBranch)
			{
				m_superBranchIdList.Add(item.Key);
			}
			m_groupList.Add(guideGroupInfo);
		}
	}

	protected override void UnInit()
	{
		base.UnInit();
		m_completeGroupIdList.Clear();
		m_binderMap.Clear();
		ResetAllState();
		UnregisterAllGuideStepTrigger();
		UnregisterListener();
	}

	private void RegisterListener()
	{
		Singleton<TickManager>.Instance.RegisterGlobalTick(OnTick);
		Singleton<EventManager>.Instance._0024wob(EventID.TeamCamp_Enter, OnTeamCampEnter);
		Singleton<EventManager>.Instance._0024xob<string, GuideObjectBinder>(EventID.GuideObjectRegister, OnGuideObjectRegister);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.GuideObjectUnregister, OnGuideObjectUnregister);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.GuideSendEnd, OnGuideSendEnd);
		Singleton<EventManager>.Instance._0024xob<int, bool>(EventID.BattleMessage_BattleStarted, OnBattleStarted);
		Singleton<EventManager>.Instance._0024Wob<bool>(EventID.WorldMap_RunningUpdateView, OnWorldMapRunningUpdateView);
		Singleton<EventManager>.Instance._0024wob(EventID.Battle_CutSceneBegin, OnCutSceneBegin);
		Singleton<EventManager>.Instance._0024wob(EventID.Battle_CutSceneEnd, OnCutSceneEnd);
	}

	private void UnregisterListener()
	{
		Singleton<TickManager>.Instance.UnregisterGlobalTick(OnTick);
		Singleton<EventManager>.Instance._0024Yob(EventID.TeamCamp_Enter, OnTeamCampEnter);
		Singleton<EventManager>.Instance._0024Zob<string, GuideObjectBinder>(EventID.GuideObjectRegister, OnGuideObjectRegister);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.GuideObjectUnregister, OnGuideObjectUnregister);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GuideSendEnd, OnGuideSendEnd);
		Singleton<EventManager>.Instance._0024Zob<int, bool>(EventID.BattleMessage_BattleStarted, OnBattleStarted);
		Singleton<EventManager>.Instance._0024zob<bool>(EventID.WorldMap_RunningUpdateView, OnWorldMapRunningUpdateView);
		Singleton<EventManager>.Instance._0024Yob(EventID.Battle_CutSceneBegin, OnCutSceneBegin);
		Singleton<EventManager>.Instance._0024Yob(EventID.Battle_CutSceneEnd, OnCutSceneEnd);
	}

	private void OnTick(float p1)
	{
		m_tempGuideTriggerList.Clear();
		m_tempGuideTriggerList.AddRange(m_guideTriggerList);
		foreach (GuideTrigger tempGuideTrigger in m_tempGuideTriggerList)
		{
			tempGuideTrigger.Tick(p1);
		}
		m_tempGuideTriggerList.Clear();
		m_tempProcesserList.Clear();
		m_tempProcesserList.AddRange(m_processerList);
		for (int num = m_tempProcesserList.Count - 1; num >= 0; num--)
		{
			m_tempProcesserList.get_Item(num).Tick(p1);
		}
		m_tempProcesserList.Clear();
		if (m_isUiEnableDirty)
		{
			m_isUiEnableDirty = false;
			if (m_isUiEnabled)
			{
				UIManager.Instance.GlobalUIInputBlockClear("Guide");
			}
			else
			{
				UIManager.Instance.GlobalUIInputEnable("Guide", p2: false);
			}
		}
	}

	private void OnTeamCampEnter()
	{
		RestartAllTrigger();
	}

	private void OnCutSceneBegin()
	{
	}

	private void OnCutSceneEnd()
	{
		if (isGuiding && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			UIManager.Instance.GlobalUIInputEnable("GuideForAfterCutSceneEnd", p2: false);
			Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.CutSceneEnd, p3: true);
			Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.CutSceneEnd, p3: true);
			Singleton<TimerManager>.Instance.Start(1.5f, () =>
			{
				UIManager.Instance.GlobalUIInputEnable("GuideForAfterCutSceneEnd", p2: true);
				Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.CutSceneEnd, p3: false);
				Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.CutSceneEnd, p3: false);
			});
		}
	}

	private void OnGuideObjectRegister(string p1, GuideObjectBinder p2)
	{
		if (m_binderMap.ContainsKey(p1))
		{
			Debug.LogErrorFormat("GuideObject SameName Registered : {0} ObjectName : {1} ContainObjectName : {2}", p1, p2.gameObject.transform.name, m_binderMap.get_Item(p1).name);
		}
		else
		{
			m_binderMap.Add(p1, p2);
		}
	}

	private void OnGuideObjectUnregister(string p1)
	{
		m_binderMap.Remove(p1);
	}

	private void OnGuideSendEnd(int p1)
	{
		for (int i = 0; i < m_processerList.Count; i++)
		{
			if (m_processerList.get_Item(i).groupInfo.id == p1)
			{
				SendCompleteGuideGroup(p1);
			}
		}
	}

	private void OnBattleStarted(int p1, bool p2)
	{
		if (!p2)
		{
			ManualTriggerGuideContain(UserGuideTriggerType.UserGuideTriggerType_BattleStarted, p1.ToString());
		}
	}

	private void OnWorldMapRunningUpdateView(bool p1)
	{
		if (!p1)
		{
			TryTriggerEnterWorldMapOrCamp(p1: true);
		}
	}

	private void OnTriggered(int p1)
	{
		bool flag = false;
		for (int i = 0; i < m_guideTriggerList.Count; i++)
		{
			if (m_guideTriggerList.get_Item(i).id == p1)
			{
				if (!CheckStepGroupComplete(p1, p2: false))
				{
					flag = true;
					break;
				}
				Debug.LogError($"[Guide] This Group is already completed: {p1}\r\n{new StackTrace()}");
			}
		}
		if (flag)
		{
			HandleTrigger(p1);
		}
	}

	private void OnProcesserEnd(GuideGroupProcesser p1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Guide);
		}
		Debug.Log($"[Guide] Guide Group {p1.groupInfo.id} Finished");
		if (p1.groupInfo.needSendSdkEvent)
		{
			int num = 12000 + p1.groupInfo.id;
			Debug.Log($"[Guide] Send SDK GuideGroup End {num}");
			Singleton<SDKProxy>.Instance.Event(num);
		}
		bool canTriggerNextGuide = m_canTriggerNextGuide;
		ResetAllState();
		UnregisterAllGuideStepTrigger();
		RegisterAllGroupFirstStep();
		Singleton<EventManager>.Instance._0024BOb(EventID.GuideStepGroupFinished, p1.groupInfo.id);
		if (p1.groupInfo.needCallCampOrWorldMapOnComplete & canTriggerNextGuide)
		{
			TryTriggerEnterWorldMapOrCamp(p1: false);
		}
	}

	private void RegisterGroupFirstStep(GuideGroupInfo p1)
	{
		if (CheckStepGroupComplete(p1, p2: false) || !p1.enabled || p1.firstStep == null)
		{
			return;
		}
		ConfigDataUserGuideStep config = p1.firstStep.config;
		RegisterTrigger(p1.id, config.TriggerType, config.TriggerParamList, config.TriggerConditionList);
		for (int i = 0; i < config.BranchGroupIdList.Count; i++)
		{
			int p2 = config.BranchGroupIdList.get_Item(i);
			GuideGroupInfo groupInfo = GetGroupInfo(p2);
			if (groupInfo != null && groupInfo.firstStep != null)
			{
				ConfigDataUserGuideStep config2 = groupInfo.firstStep.config;
				RegisterTrigger(groupInfo.id, config2.TriggerType, config2.TriggerParamList, config2.TriggerConditionList).AppendConditionInfoList(config.TriggerConditionList);
			}
		}
		for (int j = 0; j < superBranchIdList.Count; j++)
		{
			int p3 = superBranchIdList.get_Item(j);
			if (!CheckStepGroupComplete(p3, p2: false))
			{
				GuideGroupInfo groupInfo2 = GetGroupInfo(p3);
				if (groupInfo2 != null && groupInfo2.firstStep != null)
				{
					ConfigDataUserGuideStep config3 = groupInfo2.firstStep.config;
					RegisterTrigger(groupInfo2.id, config3.TriggerType, config3.TriggerParamList, config3.TriggerConditionList).AppendConditionInfoList(config.TriggerConditionList);
				}
			}
		}
	}

	private GuideTrigger RegisterTrigger(int p1, UserGuideTriggerType p2, List<string> p3, List<UserGuideTriggerConditionInfo> p4)
	{
		GuideTrigger guideTrigger = GuideFactory.CreateGuideTrigger(p2);
		guideTrigger.SetTrigger(p1, p2, p3, p4, OnTriggered);
		m_guideTriggerList.Add(guideTrigger);
		return guideTrigger;
	}

	private void RegisterAllGroupFirstStep()
	{
		Debug.Log($"[Guide] RegisterAllGroupFirstStep\r\n{new StackTrace()}");
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.needRegisterFirstStep)
			{
				RegisterGroupFirstStep(group);
			}
		}
	}

	private void UnregisterAllGuideStepTrigger()
	{
		Debug.Log($"[Guide] UnregisterAllGuideStepTrigger\r\n{new StackTrace()}");
		for (int i = 0; i < m_guideTriggerList.Count; i++)
		{
			m_guideTriggerList.get_Item(i).UnInit();
			m_guideTriggerList.get_Item(i).Release(p2: false);
		}
		m_guideTriggerList.Clear();
	}

	public void HandleTrigger(int p1)
	{
		GuideGroupInfo groupInfo = GetGroupInfo(p1);
		if (groupInfo == null)
		{
			return;
		}
		Debug.Log($"[Guide] GuideGroup {p1} Triggered\r\n{new StackTrace()}");
		ResetAllState();
		UnregisterAllGuideStepTrigger();
		SetEnableInput(EGuideEnableInputType.All, p2: false);
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Guide);
		}
		GuideGroupProcesser guideGroupProcesser = new GuideGroupProcesser();
		guideGroupProcesser.Start(groupInfo, OnProcesserEnd);
		if (guideGroupProcesser.isRunning)
		{
			m_processerList.Add(guideGroupProcesser);
		}
		if (groupInfo.needSendSdkEvent)
		{
			int num = 11000 + p1;
			Debug.Log($"[Guide] Send SDK GuideGroup Start {num}");
			Singleton<SDKProxy>.Instance.Event(num);
		}
		if (!groupInfo.needSendComplete || !groupInfo.canSkip)
		{
			return;
		}
		if (GetRecordId() == p1)
		{
			int recordCount = GetRecordCount();
			if (recordCount >= 1)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.GuideShowSkipBtn);
			}
			else
			{
				SetRecordCount(recordCount + 1);
			}
		}
		else
		{
			SetRecordId(p1);
			SetRecordCount(0);
		}
	}

	public void ResetAllState()
	{
		for (int i = 0; i < m_processerList.Count; i++)
		{
			m_processerList.get_Item(i).Stop();
		}
		m_processerList.Clear();
		m_canTriggerNextGuide = true;
		SetEnableInput(EGuideEnableInputType.All, p2: true);
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideHideAll);
		BattleStaticVar.forceNextActionActorId = 0;
		Singleton<EventManager>.Instance._0024BOb(EventID.Battle_EndWaitAfterTeamActive, MainBattleState.ETurnBlockType.Guide);
		if (Singleton<BattleManager>.HasInstance)
		{
			Singleton<BattleManager>.Instance.ResumeBattleStateMachine(BattleStateMachine.PauseType.Guide);
		}
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Guide);
		}
	}

	private void TryTriggerEnterWorldMapOrCamp(bool p1)
	{
		bool flag = false;
		if (!isGuiding && CheckWorldMapUIIsTop())
		{
			if (WorldMapUtil.CurrentStateIsCamp)
			{
				flag = true;
				ManualTriggerGuide(UserGuideTriggerType.UserGuideTriggerType_EnterCamp, null);
			}
			else if (WorldMapUtil.CurrentStateIsActivityCamp)
			{
				flag = true;
				ManualTriggerGuide(UserGuideTriggerType.UserGuideTriggerType_EnterXianjianCamp, null);
			}
			else if (HomeMainUITask.IsActive)
			{
				flag = true;
				ManualTriggerGuide(UserGuideTriggerType.UserGuideTriggerType_EnterHome, null);
			}
			else if (!p1)
			{
				flag = true;
				if (WorldMapUtil.IsCurMapWorldMap())
				{
					ManualTriggerGuide(UserGuideTriggerType.UserGuideTriggerType_EnterWorldMap, null);
				}
			}
		}
		if (!isGuiding && !flag)
		{
			Debug.Log(string.Format("[Guide] TryTriggerEnterWorldMapOrCamp: Top is {0}", UIUtility.GetUILayerIsTop("WorldMapUI")));
		}
	}

	private bool CheckWorldMapUIIsTop()
	{
		return UIUtility.CheckUILayerIsTop("WorldMapUI");
	}

	public void RestartAllTrigger()
	{
		ResetAllState();
		UnregisterAllGuideStepTrigger();
		RegisterAllGroupFirstStep();
	}

	public int GetStepState(int p1)
	{
		foreach (GuideGroupProcesser processer in m_processerList)
		{
			if (processer.TryGetStepState(p1, out var p2))
			{
				return p2;
			}
		}
		return 1;
	}

	public bool CheckStepGroupRunning(int p1)
	{
		foreach (GuideGroupProcesser processer in m_processerList)
		{
			if (processer.groupInfo.id == p1)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckConditionTriggerableByContainedActionType(UserGuideTriggerActionType p1)
	{
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.enabled && group.needRegisterFirstStep && !CheckStepGroupComplete(group, p2: false) && group.CheckContainsActionType(p1) && CheckStepGroupCondition(group.id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckConditionTriggerableByUiTaskStart(UITask p1)
	{
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.enabled && group.needRegisterFirstStep && !CheckStepGroupComplete(group, p2: false) && group.firstStep != null && group.firstStep.config != null && group.firstStep.config.TriggerType == UserGuideTriggerType.UserGuideTriggerType_UITaskStarted && group.firstStep.config.TriggerParamList.ContainsStr(p1.GetType().Name) && CheckStepGroupCondition(group.id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckConditionTriggerableByParamStr(string p1, out int p2)
	{
		p2 = 0;
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.enabled && group.needRegisterFirstStep && !CheckStepGroupComplete(group, p2: false) && group.firstStep != null && group.firstStep.config != null && group.firstStep.config.TriggerParamList.ContainsStr(p1))
			{
				p2 = group.id;
				if (CheckStepGroupCondition(group.id))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckStepGroupCondition(int p1)
	{
		GuideGroupInfo groupInfo = GetGroupInfo(p1);
		if (groupInfo != null && groupInfo.enabled && groupInfo.firstStep != null)
		{
			return groupInfo.firstStep.CheckCondition();
		}
		return false;
	}

	public bool CheckStepGroupComplete(int p1, bool p2)
	{
		GuideGroupInfo groupInfo = GetGroupInfo(p1);
		if (groupInfo != null)
		{
			return CheckStepGroupComplete(groupInfo, p2);
		}
		return true;
	}

	public bool CheckStepGroupComplete(GuideGroupInfo p1, bool p2)
	{
		if (p2)
		{
			return GameStaticVar.gamePlayer._0024yJD(p1.id);
		}
		return m_completeGroupIdList.Contains(p1.id);
	}

	public GuideGroupInfo GetGroupInfo(int p1)
	{
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.id == p1)
			{
				return group;
			}
		}
		return null;
	}

	public void ManualTriggerGuide(UserGuideTriggerType p1, List<string> p2)
	{
		for (int i = 0; i < m_guideTriggerList.Count && (m_guideTriggerList.get_Item(i).type != p1 || !m_guideTriggerList.get_Item(i).TryTrigger(p2)); i++)
		{
		}
	}

	public void ManualTriggerGuideContain(UserGuideTriggerType p1, string p2)
	{
		for (int i = 0; i < m_guideTriggerList.Count && (m_guideTriggerList.get_Item(i).type != p1 || !m_guideTriggerList.get_Item(i).TryTriggerContain(p2)); i++)
		{
		}
	}

	public void ManualTriggerGuide(int p1)
	{
		ResetAllState();
		HandleTrigger(p1);
	}

	public void SetGuideObjectActive(string p1, bool p2)
	{
		GetGuideObject(p1).SetActiveSafely(p2);
	}

	public GameObject GetGuideObject(string p1)
	{
		if (m_binderMap.TryGetValue(p1, out var value))
		{
			return value.gameObject;
		}
		return null;
	}

	public void ShowEffect(int p1, int p2, Vector3 p3, Vector3 p4, Vector3 p5)
	{
		if (m_effectMap.ContainsKey(p1))
		{
			Debug.LogError("新手引导：不能注册相同的特效id " + p1);
			return;
		}
		Transform transform = Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
		{
			EfxId = p2,
			Offset = p3
		});
		if (transform == null)
		{
			Debug.LogError("新手引导：特效不存在 " + p1);
			return;
		}
		transform.eulerAngles = p4;
		transform.localScale = p5;
		m_effectMap.Add(p1, transform.gameObject);
	}

	public void HideEffect(int p1)
	{
		if (m_effectMap.TryGetValue(p1, out var value))
		{
			Singleton<ParticleManager>.Instance._0024Ipb(value.transform);
		}
		else
		{
			Debug.LogError("新手引导：找不到特效id " + p1);
		}
	}

	public bool NeedRestartBattleSceneGuide(int p1)
	{
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.battleSceneId == p1 && group.enabled && !CheckStepGroupComplete(group, p2: false) && group.firstStep.CheckCondition())
			{
				return true;
			}
		}
		return false;
	}

	public void SendCompleteGuideGroup(int p1)
	{
		GuideGroupInfo groupInfo = GetGroupInfo(p1);
		if (groupInfo != null && groupInfo.needSendComplete)
		{
			if (!CheckStepGroupComplete(groupInfo, p2: true))
			{
				SetUserGuideNetTask setUserGuideNetTask = new SetUserGuideNetTask();
				setUserGuideNetTask.id = p1;
				setUserGuideNetTask.Start();
			}
			if (!m_completeGroupIdList.Contains(groupInfo.id))
			{
				m_completeGroupIdList.Add(p1);
			}
			Singleton<EventManager>.Instance._0024BOb(EventID.GuideStepGroupSendComplete, p1);
			SetRecordId(0);
		}
	}

	public void CompleteGuide(int p1)
	{
		ResetAllState();
		SendCompleteGuideGroup(p1);
	}

	public void CompleteAllGuide()
	{
		ResetAllState();
		foreach (GuideGroupInfo group in m_groupList)
		{
			SendCompleteGuideGroup(group.id);
		}
	}

	public void DisableAllGuide()
	{
		ResetAllState();
		foreach (GuideGroupInfo group in m_groupList)
		{
			group.enabled = false;
		}
	}

	public void SkipCurGuide()
	{
		foreach (GuideGroupProcesser processer in m_processerList)
		{
			Debug.Log($"[Guide] SkipCurGuide {processer.groupInfo.id}");
			SendCompleteGuideGroup(processer.groupInfo.id);
		}
		RestartAllTrigger();
		TryTriggerEnterWorldMapOrCamp(p1: false);
	}

	public void SkipAllGuide()
	{
		ResetAllState();
		foreach (GuideGroupInfo group in m_groupList)
		{
			SendCompleteGuideGroup(group.id);
		}
	}

	public void ResetGuideGroup(int p1, bool p2)
	{
		GuideGroupInfo groupInfo = GetGroupInfo(p1);
		if (groupInfo != null)
		{
			groupInfo.enabled = true;
			m_completeGroupIdList.Remove(p1);
			if (p2)
			{
				HandleTrigger(p1);
			}
		}
	}

	public void GuideFromStep(GuideGroupInfo p1, GuideStepInfo p2)
	{
		ResetAllState();
		UnregisterAllGuideStepTrigger();
		SetEnableInput(EGuideEnableInputType.All, p2: false);
		GuideGroupProcesser guideGroupProcesser = new GuideGroupProcesser();
		guideGroupProcesser.Start(p1, p2, OnProcesserEnd);
		if (guideGroupProcesser.isRunning)
		{
			m_processerList.Add(guideGroupProcesser);
		}
	}

	public bool NeedSortActorId(int p1)
	{
		for (int i = 0; i < m_processerList.Count; i++)
		{
			if (m_processerList.get_Item(i).groupInfo.NeedSortActorId(p1))
			{
				return true;
			}
		}
		return false;
	}

	public void SetBlockEnableInput(bool p1)
	{
		m_isBlockEnableInput = p1;
		if (m_isBlockEnableInput)
		{
			SetUIEventEnable(p1: true);
		}
		else
		{
			SetUIEventEnable(m_inputState);
		}
	}

	public void SetCanTriggerNextGuide(bool p1)
	{
		m_canTriggerNextGuide = p1;
	}

	public void SetEnableInput(EGuideEnableInputType p1, bool p2)
	{
		for (int i = 0; i < 3; i++)
		{
			if (i != (int)p1 && p1 != EGuideEnableInputType.All)
			{
				continue;
			}
			switch ((EGuideEnableInputType)i)
			{
			case EGuideEnableInputType.UIEvent:
				m_inputState = p2;
				if (!m_isBlockEnableInput)
				{
					SetUIEventEnable(p2);
				}
				break;
			case EGuideEnableInputType.ClickModel:
				SetClickModelEnable(p2);
				break;
			case EGuideEnableInputType.DragCamera:
				SetDragCameraEnable(p2);
				break;
			}
		}
	}

	private void SetUIEventEnable(bool p1)
	{
		m_isUiEnabled = p1;
		m_isUiEnableDirty = true;
	}

	private void SetClickModelEnable(bool p1)
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.UserGuide, !p1);
	}

	private void SetDragCameraEnable(bool p1)
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.UserGuide, !p1);
	}

	public void LogRunningGuideId()
	{
		for (int i = 0; i < m_processerList.Count; i++)
		{
			m_processerList.get_Item(i).LogRunningGuideId();
		}
	}

	public void LogRegisteredGuideId()
	{
	}

	private string GetRecordCountPlayerPrefsKey()
	{
		return $"GuideRecordCount_{GameStaticVar.gamePlayer._0024qkD()}";
	}

	private void SetRecordCount(int p1)
	{
		PlayerPrefs.SetInt(GetRecordCountPlayerPrefsKey(), p1);
		PlayerPrefs.Save();
	}

	private int GetRecordCount()
	{
		return PlayerPrefs.GetInt(GetRecordCountPlayerPrefsKey(), 0);
	}

	private string GetRecordIdPlayerPrefsKey()
	{
		return $"GuideRecordId_{GameStaticVar.gamePlayer._0024qkD()}";
	}

	private void SetRecordId(int p1)
	{
		PlayerPrefs.SetInt(GetRecordIdPlayerPrefsKey(), p1);
		PlayerPrefs.Save();
	}

	private int GetRecordId()
	{
		return PlayerPrefs.GetInt(GetRecordIdPlayerPrefsKey(), 0);
	}

	public void SetCanTriggerCampGuideFromBattle(bool p1)
	{
		m_canTriggerCampGuideFromBattle = p1;
	}

	public void DisableTriggerCampGuide(bool p1)
	{
		m_disableTriggerCampGuide = p1;
	}

	public bool CheckCanTriggerCampGuideOnEnter()
	{
		if (m_disableTriggerCampGuide)
		{
			return false;
		}
		if (Singleton<ProjectUGameStateMachine>.Instance._0024Opb() == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			return m_canTriggerCampGuideFromBattle;
		}
		return true;
	}
}
