using System;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TimeTriggerHandler : ITriggerHandler
{
	private TriggerElementContext m_Context;

	private ElementTriggerDataBase m_BaseTriggerData;

	private MyFloat m_Duration;

	private TriggerElement m_Owner;

	private Action<ConfigArray<ConfigTriggerElementEffect>, ElementTriggerDataBase> m_TriggerAction;

	private Func<bool> m_CanNormalTriggerFunc;

	public void Initialize(TriggerElementContext context, ElementTriggerDataBase baseTriggerData, TriggerElement owner, Action<ConfigArray<ConfigTriggerElementEffect>, ElementTriggerDataBase> triggerAction, Func<bool> canNormalTriggerFunc)
	{
		m_Context = context;
		m_BaseTriggerData = baseTriggerData;
		m_Owner = owner;
		m_TriggerAction = triggerAction;
		m_CanNormalTriggerFunc = canNormalTriggerFunc;
	}

	public void SetDuration(MyFloat duration)
	{
		m_Duration = duration;
	}

	public bool CanTrigger(ElementTriggerDataBase triggerData)
	{
		return m_CanNormalTriggerFunc();
	}

	public void OnTrigger(ElementTriggerDataBase triggerData)
	{
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_Context.TriggerType == EElementTriggerType.TimeEvent)
		{
			if (m_Context.TriggerParam1 == 1)
			{
				UpdateLoopEvent();
			}
			else if (m_Context.TriggerParam1 == 0)
			{
				UpdateTimerEvent();
			}
		}
	}

	private void UpdateLoopEvent()
	{
		MyFloat myFloat = (m_Context.TimeExeFirstFrame ? m_Context.Count : (m_Context.Count + 1)) * m_Context.Interval;
		if (m_Duration > myFloat && (m_Context.CurrentTriggerFrequency < m_Context.CfgTriggerFrequency || m_Context.CfgTriggerFrequency <= 0))
		{
			m_Context.Count++;
			m_Context.CurrentTriggerFrequency++;
			if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
			{
				BuffService.MultipleSyncElement(3, m_Owner);
			}
			if (CanTrigger(m_BaseTriggerData))
			{
				m_TriggerAction?.Invoke(m_Context.TriggerEffectList, m_BaseTriggerData);
			}
		}
	}

	private void UpdateTimerEvent()
	{
		if (m_Duration > m_Context.Interval)
		{
			m_Context.CurrentTriggerFrequency++;
			if (CanTrigger(m_BaseTriggerData))
			{
				m_TriggerAction?.Invoke(m_Context.TriggerEffectList, m_BaseTriggerData);
			}
			m_Owner.free = true;
		}
	}

	public void OnReset()
	{
		m_Context.Count = 0;
		m_Context.CurrentTriggerFrequency = 0;
		m_Duration = MyFloat.Zero;
	}
}
