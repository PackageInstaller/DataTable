using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Guide;

public abstract class GuideTrigger : ClassPoolObj
{
	private int m_id;

	private UserGuideTriggerType m_type;

	private List<UserGuideTriggerConditionInfo> m_conditionInfoList = new List<UserGuideTriggerConditionInfo>();

	private Action<int> m_actionOnTriggered;

	private bool m_triggerWaitOneTick;

	protected List<string> m_prmList;

	public int id => m_id;

	public UserGuideTriggerType type => m_type;

	public override void OnFetch()
	{
		RegisterListener();
	}

	public override void OnRelease()
	{
		m_prmList = null;
		m_actionOnTriggered = null;
		m_conditionInfoList.Clear();
	}

	public void UnInit()
	{
		UnregisterListener();
	}

	protected virtual void RegisterListener()
	{
	}

	protected virtual void UnregisterListener()
	{
	}

	public void SetTrigger(int p1, ConfigDataUserGuideStep p2, Action<int> p3)
	{
		m_id = p1;
		m_type = p2.TriggerType;
		m_prmList = p2.TriggerParamList;
		AppendConditionInfoList(p2.TriggerConditionList);
		m_actionOnTriggered = p3;
		OnSetTrigger();
	}

	public void SetTrigger(int p1, UserGuideTriggerType p2, List<string> p3, List<UserGuideTriggerConditionInfo> p4, Action<int> p5)
	{
		m_id = p1;
		m_type = p2;
		m_prmList = p3;
		AppendConditionInfoList(p4);
		m_actionOnTriggered = p5;
		OnSetTrigger();
	}

	public void AppendConditionInfoList(List<UserGuideTriggerConditionInfo> p1)
	{
		m_conditionInfoList.AddRange(p1);
	}

	public bool TryTrigger(List<string> p1)
	{
		if (this.IsReleased())
		{
			return false;
		}
		if (CheckSameParamList(p1) && CheckCondition())
		{
			Trigger();
			return true;
		}
		return false;
	}

	public bool TryTriggerContain(string p1)
	{
		if (this.IsReleased())
		{
			return false;
		}
		if (ContainsParam(p1) && CheckCondition())
		{
			Trigger();
			return true;
		}
		return false;
	}

	protected void TryTrigger()
	{
		if (!this.IsReleased())
		{
			if (CheckTrigger() && CheckCondition())
			{
				Trigger();
			}
			else
			{
				OnTriggerFailed();
			}
		}
	}

	protected void TryTriggerWaitOneTick()
	{
		m_triggerWaitOneTick = true;
	}

	private bool CheckCondition()
	{
		for (int i = 0; i < m_conditionInfoList.Count; i++)
		{
			UserGuideTriggerConditionInfo userGuideTriggerConditionInfo = m_conditionInfoList.get_Item(i);
			if (!GuideConditionUtility.CheckCondition(userGuideTriggerConditionInfo.Type, userGuideTriggerConditionInfo.Param1, userGuideTriggerConditionInfo.Param2))
			{
				return false;
			}
		}
		return true;
	}

	protected void LogCondition()
	{
	}

	private void Trigger()
	{
		if (m_actionOnTriggered != null)
		{
			m_actionOnTriggered(m_id);
		}
	}

	private bool CheckSameParamList(List<string> p1)
	{
		if (p1 == null)
		{
			return m_prmList.Count == 0;
		}
		if (m_prmList.Count != p1.Count)
		{
			return false;
		}
		for (int i = 0; i < m_prmList.Count; i++)
		{
			if (m_prmList.get_Item(i) != p1.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}

	protected bool ContainsParam(string p1, int p2 = 0)
	{
		for (int i = p2; i < m_prmList.Count; i++)
		{
			if (p1 == m_prmList.get_Item(i))
			{
				return true;
			}
		}
		return false;
	}

	protected T GetParam<T>(int p1)
	{
		if (m_prmList != null && p1 >= 0 && p1 < m_prmList.Count && BasicTypeMethodUtility.TryParse<T>(m_prmList.get_Item(p1), out var p2))
		{
			return p2;
		}
		return default;
	}

	public void Tick(float p1)
	{
		if (m_triggerWaitOneTick)
		{
			m_triggerWaitOneTick = false;
			TryTrigger();
		}
	}

	protected abstract bool CheckTrigger();

	protected virtual void OnSetTrigger()
	{
	}

	protected virtual void OnTriggerFailed()
	{
	}
}
