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
			if (CheckStepGroupComplete(guideGroupInfo, _1: true))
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
		Singleton<EventManager>.Instance._0024MNb(EventID.TeamCamp_Enter, OnTeamCampEnter);
		Singleton<EventManager>.Instance._0024NNb<string, GuideObjectBinder>(EventID.GuideObjectRegister, OnGuideObjectRegister);
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.GuideObjectUnregister, OnGuideObjectUnregister);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.GuideSendEnd, OnGuideSendEnd);
		Singleton<EventManager>.Instance._0024NNb<int, bool>(EventID.BattleMessage_BattleStarted, OnBattleStarted);
		Singleton<EventManager>.Instance._0024nNb<bool>(EventID.WorldMap_RunningUpdateView, OnWorldMapRunningUpdateView);
		Singleton<EventManager>.Instance._0024MNb(EventID.Battle_CutSceneBegin, OnCutSceneBegin);
		Singleton<EventManager>.Instance._0024MNb(EventID.Battle_CutSceneEnd, OnCutSceneEnd);
	}

	private void UnregisterListener()
	{
		Singleton<TickManager>.Instance.UnregisterGlobalTick(OnTick);
		Singleton<EventManager>.Instance._0024pNb(EventID.TeamCamp_Enter, OnTeamCampEnter);
		Singleton<EventManager>.Instance._0024qNb<string, GuideObjectBinder>(EventID.GuideObjectRegister, OnGuideObjectRegister);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.GuideObjectUnregister, OnGuideObjectUnregister);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.GuideSendEnd, OnGuideSendEnd);
		Singleton<EventManager>.Instance._0024qNb<int, bool>(EventID.BattleMessage_BattleStarted, OnBattleStarted);
		Singleton<EventManager>.Instance._0024PNb<bool>(EventID.WorldMap_RunningUpdateView, OnWorldMapRunningUpdateView);
		Singleton<EventManager>.Instance._0024pNb(EventID.Battle_CutSceneBegin, OnCutSceneBegin);
		Singleton<EventManager>.Instance._0024pNb(EventID.Battle_CutSceneEnd, OnCutSceneEnd);
	}

	private void OnTick(float _1)
	{
		m_tempGuideTriggerList.Clear();
		m_tempGuideTriggerList.AddRange(m_guideTriggerList);
		foreach (GuideTrigger tempGuideTrigger in m_tempGuideTriggerList)
		{
			tempGuideTrigger.Tick(_1);
		}
		m_tempGuideTriggerList.Clear();
		m_tempProcesserList.Clear();
		m_tempProcesserList.AddRange(m_processerList);
		for (int num = m_tempProcesserList.Count - 1; num >= 0; num--)
		{
			m_tempProcesserList.get_Item(num).Tick(_1);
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
				UIManager.Instance.GlobalUIInputEnable("Guide", _1: false);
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
			UIManager.Instance.GlobalUIInputEnable("GuideForAfterCutSceneEnd", _1: false);
			Singleton<EventManager>.Instance._0024SNb(EventID.TouchClickLockEvent, TouchLockType.CutSceneEnd, _1: true);
			Singleton<EventManager>.Instance._0024SNb(EventID.TouchMoveLockEvent, TouchLockType.CutSceneEnd, _1: true);
			Singleton<TimerManager>.Instance.Start(1.5f, () =>
			{
				UIManager.Instance.GlobalUIInputEnable("GuideForAfterCutSceneEnd", _1: true);
				Singleton<EventManager>.Instance._0024SNb(EventID.TouchClickLockEvent, TouchLockType.CutSceneEnd, _1: false);
				Singleton<EventManager>.Instance._0024SNb(EventID.TouchMoveLockEvent, TouchLockType.CutSceneEnd, _1: false);
			});
		}
	}

	private void OnGuideObjectRegister(string _1, GuideObjectBinder _1)
	{
		if (m_binderMap.ContainsKey(_1))
		{
			Debug.LogErrorFormat("GuideObject SameName Registered : {0} ObjectName : {1} ContainObjectName : {2}", _1, _1.gameObject.transform.name, m_binderMap.get_Item(_1).name);
		}
		else
		{
			m_binderMap.Add(_1, _1);
		}
	}

	private void OnGuideObjectUnregister(string _1)
	{
		m_binderMap.Remove(_1);
	}

	private void OnGuideSendEnd(int _1)
	{
		for (int i = 0; i < m_processerList.Count; i++)
		{
			if (m_processerList.get_Item(i).groupInfo.id == _1)
			{
				SendCompleteGuideGroup(_1);
			}
		}
	}

	private void OnBattleStarted(int _1, bool _1)
	{
		if (!_1)
		{
			ManualTriggerGuideContain(UserGuideTriggerType.UserGuideTriggerType_BattleStarted, _1.ToString());
		}
	}

	private void OnWorldMapRunningUpdateView(bool _1)
	{
		if (!_1)
		{
			TryTriggerEnterWorldMapOrCamp(_1: true);
		}
	}

	private void OnTriggered(int _1)
	{
		bool flag = false;
		for (int i = 0; i < m_guideTriggerList.Count; i++)
		{
			if (m_guideTriggerList.get_Item(i).id == _1)
			{
				if (!CheckStepGroupComplete(_1, _1: false))
				{
					flag = true;
					break;
				}
				Debug.LogError($"[Guide] This Group is already completed: {_1}\r\n{new StackTrace()}");
			}
		}
		if (flag)
		{
			HandleTrigger(_1);
		}
	}

	private void OnProcesserEnd(GuideGroupProcesser _1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Guide);
		}
		Debug.Log($"[Guide] Guide Group {_1.groupInfo.id} Finished");
		if (_1.groupInfo.needSendSdkEvent)
		{
			int num = 12000 + _1.groupInfo.id;
			Debug.Log($"[Guide] Send SDK GuideGroup End {num}");
			Singleton<SDKProxy>.Instance.Event(num);
		}
		bool canTriggerNextGuide = m_canTriggerNextGuide;
		ResetAllState();
		UnregisterAllGuideStepTrigger();
		RegisterAllGroupFirstStep();
		Singleton<EventManager>.Instance._0024sNb(EventID.GuideStepGroupFinished, _1.groupInfo.id);
		if (_1.groupInfo.needCallCampOrWorldMapOnComplete & canTriggerNextGuide)
		{
			TryTriggerEnterWorldMapOrCamp(_1: false);
		}
	}

	private void RegisterGroupFirstStep(GuideGroupInfo _1)
	{
		if (CheckStepGroupComplete(_1, _1: false) || !_1.enabled || _1.firstStep == null)
		{
			return;
		}
		ConfigDataUserGuideStep config = _1.firstStep.config;
		RegisterTrigger(_1.id, config.TriggerType, config.TriggerParamList, config.TriggerConditionList);
		for (int i = 0; i < config.BranchGroupIdList.Count; i++)
		{
			int num = config.BranchGroupIdList.get_Item(i);
			GuideGroupInfo groupInfo = GetGroupInfo(num);
			if (groupInfo != null && groupInfo.firstStep != null)
			{
				ConfigDataUserGuideStep config2 = groupInfo.firstStep.config;
				RegisterTrigger(groupInfo.id, config2.TriggerType, config2.TriggerParamList, config2.TriggerConditionList).AppendConditionInfoList(config.TriggerConditionList);
			}
		}
		for (int j = 0; j < superBranchIdList.Count; j++)
		{
			int num2 = superBranchIdList.get_Item(j);
			if (!CheckStepGroupComplete(num2, _1: false))
			{
				GuideGroupInfo groupInfo2 = GetGroupInfo(num2);
				if (groupInfo2 != null && groupInfo2.firstStep != null)
				{
					ConfigDataUserGuideStep config3 = groupInfo2.firstStep.config;
					RegisterTrigger(groupInfo2.id, config3.TriggerType, config3.TriggerParamList, config3.TriggerConditionList).AppendConditionInfoList(config.TriggerConditionList);
				}
			}
		}
	}

	private GuideTrigger RegisterTrigger(int _1, UserGuideTriggerType _1, List<string> _1, List<UserGuideTriggerConditionInfo> _1)
	{
		GuideTrigger guideTrigger = GuideFactory.CreateGuideTrigger(_1);
		guideTrigger.SetTrigger(_1, _1, _1, _1, OnTriggered);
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
			m_guideTriggerList.get_Item(i).Release(_1: false);
		}
		m_guideTriggerList.Clear();
	}

	public void HandleTrigger(int _1)
	{
		GuideGroupInfo groupInfo = GetGroupInfo(_1);
		if (groupInfo == null)
		{
			return;
		}
		Debug.Log($"[Guide] GuideGroup {_1} Triggered\r\n{new StackTrace()}");
		ResetAllState();
		UnregisterAllGuideStepTrigger();
		SetEnableInput(EGuideEnableInputType.All, _1: false);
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
			int num = 11000 + _1;
			Debug.Log($"[Guide] Send SDK GuideGroup Start {num}");
			Singleton<SDKProxy>.Instance.Event(num);
		}
		if (!groupInfo.needSendComplete || !groupInfo.canSkip)
		{
			return;
		}
		if (GetRecordId() == _1)
		{
			int recordCount = GetRecordCount();
			if (recordCount >= 1)
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.GuideShowSkipBtn);
			}
			else
			{
				SetRecordCount(recordCount + 1);
			}
		}
		else
		{
			SetRecordId(_1);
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
		SetEnableInput(EGuideEnableInputType.All, _1: true);
		Singleton<EventManager>.Instance._0024RNb(EventID.GuideHideAll);
		BattleStaticVar.forceNextActionActorId = 0;
		Singleton<EventManager>.Instance._0024sNb(EventID.Battle_EndWaitAfterTeamActive, MainBattleState.ETurnBlockType.Guide);
		if (Singleton<BattleManager>.HasInstance)
		{
			Singleton<BattleManager>.Instance.ResumeBattleStateMachine(BattleStateMachine.PauseType.Guide);
		}
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Guide);
		}
	}

	private void TryTriggerEnterWorldMapOrCamp(bool _1)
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
			else if (!_1)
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

	public int GetStepState(int _1)
	{
		foreach (GuideGroupProcesser processer in m_processerList)
		{
			if (processer.TryGetStepState(_1, out var _2))
			{
				return _2;
			}
		}
		return 1;
	}

	public bool CheckStepGroupRunning(int _1)
	{
		foreach (GuideGroupProcesser processer in m_processerList)
		{
			if (processer.groupInfo.id == _1)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckConditionTriggerableByContainedActionType(UserGuideTriggerActionType _1)
	{
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.enabled && group.needRegisterFirstStep && !CheckStepGroupComplete(group, _1: false) && group.CheckContainsActionType(_1) && CheckStepGroupCondition(group.id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckConditionTriggerableByUiTaskStart(UITask _1)
	{
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.enabled && group.needRegisterFirstStep && !CheckStepGroupComplete(group, _1: false) && group.firstStep != null && group.firstStep.config != null && group.firstStep.config.TriggerType == UserGuideTriggerType.UserGuideTriggerType_UITaskStarted && group.firstStep.config.TriggerParamList.ContainsStr(_1.GetType().Name) && CheckStepGroupCondition(group.id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckConditionTriggerableByParamStr(string _1, out int _1)
	{
		_1 = 0;
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.enabled && group.needRegisterFirstStep && !CheckStepGroupComplete(group, _1: false) && group.firstStep != null && group.firstStep.config != null && group.firstStep.config.TriggerParamList.ContainsStr(_1))
			{
				_1 = group.id;
				if (CheckStepGroupCondition(group.id))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckStepGroupCondition(int _1)
	{
		GuideGroupInfo groupInfo = GetGroupInfo(_1);
		if (groupInfo != null && groupInfo.enabled && groupInfo.firstStep != null)
		{
			return groupInfo.firstStep.CheckCondition();
		}
		return false;
	}

	public bool CheckStepGroupComplete(int _1, bool _1)
	{
		GuideGroupInfo groupInfo = GetGroupInfo(_1);
		if (groupInfo != null)
		{
			return CheckStepGroupComplete(groupInfo, _1);
		}
		return true;
	}

	public bool CheckStepGroupComplete(GuideGroupInfo _1, bool _1)
	{
		if (_1)
		{
			return GameStaticVar.gamePlayer._0024XDD(_1.id);
		}
		return m_completeGroupIdList.Contains(_1.id);
	}

	public GuideGroupInfo GetGroupInfo(int _1)
	{
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.id == _1)
			{
				return group;
			}
		}
		return null;
	}

	public void ManualTriggerGuide(UserGuideTriggerType _1, List<string> _1)
	{
		for (int i = 0; i < m_guideTriggerList.Count && (m_guideTriggerList.get_Item(i).type != _1 || !m_guideTriggerList.get_Item(i).TryTrigger(_1)); i++)
		{
		}
	}

	public void ManualTriggerGuideContain(UserGuideTriggerType _1, string _1)
	{
		for (int i = 0; i < m_guideTriggerList.Count && (m_guideTriggerList.get_Item(i).type != _1 || !m_guideTriggerList.get_Item(i).TryTriggerContain(_1)); i++)
		{
		}
	}

	public void ManualTriggerGuide(int _1)
	{
		ResetAllState();
		HandleTrigger(_1);
	}

	public void SetGuideObjectActive(string _1, bool _1)
	{
		GetGuideObject(_1).SetActiveSafely(_1);
	}

	public GameObject GetGuideObject(string _1)
	{
		if (m_binderMap.TryGetValue(_1, out var value))
		{
			return value.gameObject;
		}
		return null;
	}

	public void ShowEffect(int _1, int _1, Vector3 _1, Vector3 _1, Vector3 _1)
	{
		if (m_effectMap.ContainsKey(_1))
		{
			Debug.LogError("新手引导：不能注册相同的特效id " + _1);
			return;
		}
		Transform transform = Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
		{
			EfxId = _1,
			Offset = _1
		});
		if (transform == null)
		{
			Debug.LogError("新手引导：特效不存在 " + _1);
			return;
		}
		transform.eulerAngles = _1;
		transform.localScale = _1;
		m_effectMap.Add(_1, transform.gameObject);
	}

	public void HideEffect(int _1)
	{
		if (m_effectMap.TryGetValue(_1, out var value))
		{
			Singleton<ParticleManager>.Instance._0024zob(value.transform);
		}
		else
		{
			Debug.LogError("新手引导：找不到特效id " + _1);
		}
	}

	public bool NeedRestartBattleSceneGuide(int _1)
	{
		foreach (GuideGroupInfo group in m_groupList)
		{
			if (group.battleSceneId == _1 && group.enabled && !CheckStepGroupComplete(group, _1: false) && group.firstStep.CheckCondition())
			{
				return true;
			}
		}
		return false;
	}

	public void SendCompleteGuideGroup(int _1)
	{
		GuideGroupInfo groupInfo = GetGroupInfo(_1);
		if (groupInfo != null && groupInfo.needSendComplete)
		{
			if (!CheckStepGroupComplete(groupInfo, _1: true))
			{
				SetUserGuideNetTask setUserGuideNetTask = new SetUserGuideNetTask();
				setUserGuideNetTask.id = _1;
				setUserGuideNetTask.Start();
			}
			if (!m_completeGroupIdList.Contains(groupInfo.id))
			{
				m_completeGroupIdList.Add(_1);
			}
			Singleton<EventManager>.Instance._0024sNb(EventID.GuideStepGroupSendComplete, _1);
			SetRecordId(0);
		}
	}

	public void CompleteGuide(int _1)
	{
		ResetAllState();
		SendCompleteGuideGroup(_1);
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
		TryTriggerEnterWorldMapOrCamp(_1: false);
	}

	public void SkipAllGuide()
	{
		ResetAllState();
		foreach (GuideGroupInfo group in m_groupList)
		{
			SendCompleteGuideGroup(group.id);
		}
	}

	public void ResetGuideGroup(int _1, bool _1)
	{
		GuideGroupInfo groupInfo = GetGroupInfo(_1);
		if (groupInfo != null)
		{
			groupInfo.enabled = true;
			m_completeGroupIdList.Remove(_1);
			if (_1)
			{
				HandleTrigger(_1);
			}
		}
	}

	public void GuideFromStep(GuideGroupInfo _1, GuideStepInfo _1)
	{
		ResetAllState();
		UnregisterAllGuideStepTrigger();
		SetEnableInput(EGuideEnableInputType.All, _1: false);
		GuideGroupProcesser guideGroupProcesser = new GuideGroupProcesser();
		guideGroupProcesser.Start(_1, _1, OnProcesserEnd);
		if (guideGroupProcesser.isRunning)
		{
			m_processerList.Add(guideGroupProcesser);
		}
	}

	public bool NeedSortActorId(int _1)
	{
		for (int i = 0; i < m_processerList.Count; i++)
		{
			if (m_processerList.get_Item(i).groupInfo.NeedSortActorId(_1))
			{
				return true;
			}
		}
		return false;
	}

	public void SetBlockEnableInput(bool _1)
	{
		m_isBlockEnableInput = _1;
		if (m_isBlockEnableInput)
		{
			SetUIEventEnable(_1: true);
		}
		else
		{
			SetUIEventEnable(m_inputState);
		}
	}

	public void SetCanTriggerNextGuide(bool _1)
	{
		m_canTriggerNextGuide = _1;
	}

	public void SetEnableInput(EGuideEnableInputType _1, bool _1)
	{
		for (int i = 0; i < 3; i++)
		{
			if (i != (int)_1 && _1 != EGuideEnableInputType.All)
			{
				continue;
			}
			switch ((EGuideEnableInputType)i)
			{
			case EGuideEnableInputType.UIEvent:
				m_inputState = _1;
				if (!m_isBlockEnableInput)
				{
					SetUIEventEnable(_1);
				}
				break;
			case EGuideEnableInputType.ClickModel:
				SetClickModelEnable(_1);
				break;
			case EGuideEnableInputType.DragCamera:
				SetDragCameraEnable(_1);
				break;
			}
		}
	}

	private void SetUIEventEnable(bool _1)
	{
		m_isUiEnabled = _1;
		m_isUiEnableDirty = true;
	}

	private void SetClickModelEnable(bool _1)
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.TouchClickLockEvent, TouchLockType.UserGuide, !_1);
	}

	private void SetDragCameraEnable(bool _1)
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.TouchMoveLockEvent, TouchLockType.UserGuide, !_1);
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
		return $"GuideRecordCount_{GameStaticVar.gamePlayer._0024PeD()}";
	}

	private void SetRecordCount(int _1)
	{
		PlayerPrefs.SetInt(GetRecordCountPlayerPrefsKey(), _1);
		PlayerPrefs.Save();
	}

	private int GetRecordCount()
	{
		return PlayerPrefs.GetInt(GetRecordCountPlayerPrefsKey(), 0);
	}

	private string GetRecordIdPlayerPrefsKey()
	{
		return $"GuideRecordId_{GameStaticVar.gamePlayer._0024PeD()}";
	}

	private void SetRecordId(int _1)
	{
		PlayerPrefs.SetInt(GetRecordIdPlayerPrefsKey(), _1);
		PlayerPrefs.Save();
	}

	private int GetRecordId()
	{
		return PlayerPrefs.GetInt(GetRecordIdPlayerPrefsKey(), 0);
	}

	public void SetCanTriggerCampGuideFromBattle(bool _1)
	{
		m_canTriggerCampGuideFromBattle = _1;
	}

	public void DisableTriggerCampGuide(bool _1)
	{
		m_disableTriggerCampGuide = _1;
	}

	public bool CheckCanTriggerCampGuideOnEnter()
	{
		if (m_disableTriggerCampGuide)
		{
			return false;
		}
		if (Singleton<ProjectUGameStateMachine>.Instance._0024DOb() == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			return m_canTriggerCampGuideFromBattle;
		}
		return true;
	}
}
