using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Extension;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class Trigger : IClass
{
	public Action triggerHandle;

	public List<BaseTriggerCondition> conditions = new List<BaseTriggerCondition>(1);

	public List<BaseTriggerEffect> effects = new List<BaseTriggerEffect>(1);

	public int triggerLimits;

	public MyVector3 position;

	public MyQuaternion rotation;

	private int triggeredTimes;

	private bool m_stop;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(TriggerData data)
	{
		m_stop = false;
		triggerLimits = data.triggerLimits;
		position = data.position;
		rotation = MyQuaternion.Euler(data.rotation.x, data.rotation.y, data.rotation.z);
		triggeredTimes = 0;
		for (int i = 0; i < data.conditionParams.Count; i++)
		{
			TriggerConditionParams triggerConditionParams = data.conditionParams.get_Item(i);
			BaseTriggerCondition baseTriggerCondition = ClassManagerExtension.Get(triggerConditionParams.className) as BaseTriggerCondition;
			baseTriggerCondition.owner = this;
			baseTriggerCondition.connectionOperator = triggerConditionParams.connectionOperator;
			baseTriggerCondition.Parse(triggerConditionParams);
			conditions.Add(baseTriggerCondition);
		}
		for (int j = 0; j < data.effectParams.Count; j++)
		{
			TriggerEffectParams triggerEffectParams = data.effectParams.get_Item(j);
			IClass obj = ClassManagerExtension.Get(triggerEffectParams.className);
			if (obj != null && obj is BaseTriggerEffect baseTriggerEffect)
			{
				baseTriggerEffect.owner = this;
				baseTriggerEffect.Parse(triggerEffectParams, this);
				effects.Add(baseTriggerEffect);
			}
		}
	}

	public void Transmit(ETransmitType type, BaseTransmitArgs args)
	{
		foreach (BaseTriggerCondition condition in conditions)
		{
			if (condition is ITransmit transmit)
			{
				transmit.OnTransmit(type, args);
			}
		}
		foreach (BaseTriggerEffect effect in effects)
		{
			if (effect is ITransmit transmit2)
			{
				transmit2.OnTransmit(type, args);
			}
		}
	}

	private bool IsMeetConditions()
	{
		bool flag = true;
		foreach (BaseTriggerCondition condition in conditions)
		{
			bool flag2 = condition.Validate();
			switch (condition.connectionOperator)
			{
			case TriggerData.ConditionConnectionOperator.And:
				flag &= flag2;
				break;
			case TriggerData.ConditionConnectionOperator.Or:
				flag |= flag2;
				break;
			}
		}
		return flag;
	}

	private void OnTriggerEffect()
	{
		triggerHandle?.Invoke();
		for (int i = 0; i < effects.Count; i++)
		{
			effects.get_Item(i).Execute();
		}
	}

	public virtual void LateUpdate()
	{
	}

	public void Stop()
	{
		m_stop = true;
	}

	public void Resume()
	{
		m_stop = false;
	}

	void IClass.OnReset()
	{
		triggerHandle = null;
		foreach (BaseTriggerCondition condition in conditions)
		{
			ClassManager.Free(condition);
		}
		foreach (BaseTriggerEffect effect in effects)
		{
			ClassManager.Free(effect);
		}
		m_stop = false;
		conditions.Clear();
		effects.Clear();
	}
}
