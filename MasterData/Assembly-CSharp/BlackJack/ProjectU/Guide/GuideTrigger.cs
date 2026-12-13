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

	public void SetTrigger(int _1, ConfigDataUserGuideStep _1, Action<int> _1)
	{
		m_id = _1;
		m_type = _1.TriggerType;
		m_prmList = _1.TriggerParamList;
		AppendConditionInfoList(_1.TriggerConditionList);
		m_actionOnTriggered = _1;
		OnSetTrigger();
	}

	public void SetTrigger(int _1, UserGuideTriggerType _1, List<string> _1, List<UserGuideTriggerConditionInfo> _1, Action<int> _1)
	{
		m_id = _1;
		m_type = _1;
		m_prmList = _1;
		AppendConditionInfoList(_1);
		m_actionOnTriggered = _1;
		OnSetTrigger();
	}

	public void AppendConditionInfoList(List<UserGuideTriggerConditionInfo> _1)
	{
		m_conditionInfoList.AddRange(_1);
	}

	public bool TryTrigger(List<string> _1)
	{
		if (this.IsReleased())
		{
			return false;
		}
		if (CheckSameParamList(_1) && CheckCondition())
		{
			Trigger();
			return true;
		}
		return false;
	}

	public bool TryTriggerContain(string _1)
	{
		if (this.IsReleased())
		{
			return false;
		}
		if (ContainsParam(_1) && CheckCondition())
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

	private bool CheckSameParamList(List<string> _1)
	{
		if (_1 == null)
		{
			return m_prmList.Count == 0;
		}
		if (m_prmList.Count != _1.Count)
		{
			return false;
		}
		for (int i = 0; i < m_prmList.Count; i++)
		{
			if (m_prmList.get_Item(i) != _1.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}

	protected bool ContainsParam(string _1, int _1 = 0)
	{
		for (int i = _1; i < m_prmList.Count; i++)
		{
			if (_1 == m_prmList.get_Item(i))
			{
				return true;
			}
		}
		return false;
	}

	protected T GetParam<T>(int _1)
	{
		if (m_prmList != null && _1 >= 0 && _1 < m_prmList.Count && BasicTypeMethodUtility.TryParse<T>(m_prmList.get_Item(_1), out var _2))
		{
			return _2;
		}
		return default;
	}

	public void Tick(float _1)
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
