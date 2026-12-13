using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

public class GuideGroupProcesser
{
	private int m_index;

	private GuideGroupInfo m_groupInfo;

	private GuideAction m_action;

	private GuideTrigger m_guideTrigger;

	private Action<GuideGroupProcesser> m_actionOnEnd;

	private List<GuideGroupProcesser> m_extraProcesserList = new List<GuideGroupProcesser>();

	private List<GuideTrigger> m_extraTriggerList = new List<GuideTrigger>();

	private bool m_isRunning;

	private bool m_isRunningAction;

	private bool m_isSuberBranch;

	public bool isRunning => m_isRunning;

	public bool isRunningAction => m_isRunningAction;

	public bool isLast => m_index == m_groupInfo.stepCount - 1;

	public bool needComplete => m_index >= m_groupInfo.stepCount;

	public GuideGroupInfo groupInfo => m_groupInfo;

	public GuideStepInfo curStep => m_groupInfo.GetStepInfo(m_index);

	public GuideAction curAction => m_action;

	public void Start(GuideGroupInfo _1, Action<GuideGroupProcesser> _1)
	{
		m_groupInfo = _1;
		m_index = 0;
		m_actionOnEnd = _1;
		m_isRunning = true;
		HandleAction(_1.firstStep);
		m_isSuberBranch = _1.isSuperBranch;
	}

	public void Start(GuideGroupInfo _1, GuideStepInfo _1, Action<GuideGroupProcesser> _1)
	{
		m_groupInfo = _1;
		m_index = 0;
		m_actionOnEnd = _1;
		m_isRunning = true;
		m_index = m_groupInfo.stepList.IndexOf(_1);
		RegisterCurStepTrigger();
	}

	public void Stop()
	{
		m_isRunning = false;
		if (m_guideTrigger != null)
		{
			m_guideTrigger.UnInit();
			m_guideTrigger.Release(_1: false);
		}
		m_guideTrigger = null;
		if (m_action != null)
		{
			m_action.Abort();
			m_action.Release(_1: false);
		}
		m_action = null;
		for (int i = 0; i < m_extraTriggerList.Count; i++)
		{
			m_extraTriggerList.get_Item(i).UnInit();
			m_extraTriggerList.get_Item(i).Release(_1: false);
		}
		m_extraTriggerList.Clear();
		for (int j = 0; j < m_extraProcesserList.Count; j++)
		{
			m_extraProcesserList.get_Item(j).Stop();
		}
		m_extraProcesserList.Clear();
	}

	public void Tick(float _1)
	{
		if (m_guideTrigger != null)
		{
			m_guideTrigger.Tick(_1);
		}
		if (m_action != null)
		{
			m_action.Tick(_1);
		}
		for (int num = m_extraTriggerList.Count - 1; num >= 0; num--)
		{
			m_extraTriggerList.get_Item(num).Tick(_1);
		}
		for (int num2 = m_extraProcesserList.Count - 1; num2 >= 0; num2--)
		{
			m_extraProcesserList.get_Item(num2).Tick(_1);
		}
	}

	public void StepNext()
	{
		m_index++;
	}

	private void HandleAction(GuideStepInfo _1)
	{
		if (m_action != null)
		{
			m_action.Release(_1: false);
		}
		m_isRunningAction = true;
		_1.SendStartCheckEventIdList();
		m_action = GuideFactory.CreateGuideAction(_1.config.TriggerActionType);
		m_action.Handle(m_groupInfo.id, _1.id, _1.config.TriggerActionParamList, OnActionEnd);
	}

	public void LogRunningGuideId()
	{
		if (curStep != null)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XYFormat_NoviceGuideIsExecutingID_X_Executing_Y), curStep.id, m_action != null && m_action.isHandling));
		}
		for (int i = 0; i < m_extraProcesserList.Count; i++)
		{
			m_extraProcesserList.get_Item(i).LogRunningGuideId();
		}
	}

	private void OnActionEnd(int _1)
	{
		if (_1 != curStep.id)
		{
			Debug.LogError("Cannot End Guide Action Except Current!");
			return;
		}
		if (m_action != null)
		{
			m_action.Release(_1: false);
			m_action = null;
		}
		if (groupInfo.needSendSdkEvent)
		{
			int num = 100000 + _1;
			Debug.Log($"[Guide] Send SDK GuideStep End {num}");
			Singleton<SDKProxy>.Instance.Event(num);
		}
		m_isRunningAction = false;
		for (int i = 0; i < m_extraProcesserList.Count; i++)
		{
			m_extraProcesserList.get_Item(i).Stop();
		}
		m_extraProcesserList.Clear();
		curStep.SendEndCheckEventIdList();
		Singleton<EventManager>.Instance._0024VNb(EventID.GuideStepFinished, _1);
		StepNext();
		RegisterCurStepTrigger();
	}

	private void RegisterCurStepTrigger()
	{
		bool flag = false;
		if (needComplete)
		{
			Singleton<GuideManager>.Instance.SendCompleteGuideGroup(groupInfo.id);
			Stop();
			if (m_actionOnEnd != null)
			{
				m_actionOnEnd(this);
			}
		}
		else if (curStep.CheckInterruptCondition())
		{
			Singleton<GuideManager>.Instance.RestartAllTrigger();
		}
		else if (curStep.needAutoHandle)
		{
			flag = true;
		}
		else
		{
			ConfigDataUserGuideStep config = curStep.config;
			m_guideTrigger = GuideFactory.CreateGuideTrigger(config.TriggerType);
			m_guideTrigger.SetTrigger(config.ID, config, OnTriggered);
			for (int i = 0; i < config.BranchGroupIdList.Count; i++)
			{
				int num = config.BranchGroupIdList.get_Item(i);
				GuideGroupInfo guideGroupInfo = Singleton<GuideManager>.Instance.GetGroupInfo(num);
				if (guideGroupInfo != null && guideGroupInfo.firstStep != null)
				{
					ConfigDataUserGuideStep config2 = guideGroupInfo.firstStep.config;
					GuideTrigger guideTrigger = GuideFactory.CreateGuideTrigger(config2.TriggerType);
					guideTrigger.SetTrigger(guideGroupInfo.id, config2, OnExtraTriggered);
					m_extraTriggerList.Add(guideTrigger);
				}
			}
			if (!m_isSuberBranch)
			{
				for (int j = 0; j < Singleton<GuideManager>.Instance.superBranchIdList.Count; j++)
				{
					int num2 = Singleton<GuideManager>.Instance.superBranchIdList.get_Item(j);
					if (!Singleton<GuideManager>.Instance.CheckStepGroupComplete(num2, _1: false))
					{
						GuideGroupInfo guideGroupInfo2 = Singleton<GuideManager>.Instance.GetGroupInfo(num2);
						if (guideGroupInfo2 != null && guideGroupInfo2.firstStep != null)
						{
							ConfigDataUserGuideStep config3 = guideGroupInfo2.firstStep.config;
							GuideTrigger guideTrigger2 = GuideFactory.CreateGuideTrigger(config3.TriggerType);
							guideTrigger2.SetTrigger(guideGroupInfo2.id, config3, OnExtraTriggered);
							m_extraTriggerList.Add(guideTrigger2);
						}
					}
				}
			}
		}
		if (flag)
		{
			HandleAction(curStep);
		}
	}

	private void OnTriggered(int _1)
	{
		if (_1 != curStep.id)
		{
			Debug.LogError("Cannot End Guide Action Except Current!");
			return;
		}
		Debug.Log($"[Guide] GuideStep {_1} Triggered\r\n{new StackTrace()}");
		if (m_guideTrigger != null)
		{
			m_guideTrigger.UnInit();
			m_guideTrigger.Release(_1: false);
			m_guideTrigger = null;
		}
		for (int i = 0; i < m_extraTriggerList.Count; i++)
		{
			m_extraTriggerList.get_Item(i).UnInit();
			m_extraTriggerList.get_Item(i).Release(_1: false);
		}
		m_extraTriggerList.Clear();
		HandleAction(curStep);
	}

	private void OnExtraTriggered(int _1)
	{
		Debug.Log($"[Guide] ExtraGuideGroup {_1} Triggered\r\n{new StackTrace()}");
		GuideTrigger guideTrigger = null;
		for (int i = 0; i < m_extraTriggerList.Count; i++)
		{
			if (m_extraTriggerList.get_Item(i).id == _1)
			{
				guideTrigger = m_extraTriggerList.get_Item(i);
				break;
			}
		}
		if (guideTrigger == null)
		{
			Debug.LogError($"[Guide] ExtraGroup {_1} Is Not Valid");
			return;
		}
		guideTrigger.UnInit();
		guideTrigger.Release(_1: false);
		if (!curStep.config.BranchGroupIdList.Contains(_1) && !Singleton<GuideManager>.Instance.superBranchIdList.Contains(_1))
		{
			Debug.LogError($"[Guide] ExtraGroup {_1} Is Not Branch");
			return;
		}
		GuideGroupInfo guideGroupInfo = Singleton<GuideManager>.Instance.GetGroupInfo(_1);
		if (guideGroupInfo != null)
		{
			GuideGroupProcesser guideGroupProcesser = new GuideGroupProcesser();
			guideGroupProcesser.Start(guideGroupInfo, OnExtraProcesserEnd);
			if (guideGroupProcesser.isRunning)
			{
				m_extraProcesserList.Add(guideGroupProcesser);
			}
		}
	}

	private void OnExtraProcesserEnd(GuideGroupProcesser _1)
	{
		Debug.Log($"[Guide] Guide Group Extra {_1.groupInfo.id} Finished");
		Singleton<GuideManager>.Instance.SetEnableInput(EGuideEnableInputType.All, _1: true);
		m_extraProcesserList.Remove(_1);
	}

	public bool TryGetStepState(int _1, out int _1)
	{
		_1 = 0;
		for (int i = 0; i < m_groupInfo.stepList.Count; i++)
		{
			if (m_groupInfo.stepList.get_Item(i).id == _1)
			{
				_1 = i.CompareTo(m_index);
				return true;
			}
		}
		return false;
	}
}
