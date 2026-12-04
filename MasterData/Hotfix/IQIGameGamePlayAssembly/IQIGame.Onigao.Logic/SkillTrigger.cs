using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger : IReusableClass
{
	protected Skill skill;

	private List<int> _listenerID = new List<int>();

	private int _priority;

	public long triggerPart;

	protected virtual ESkillTriggerType triggerType => ESkillTriggerType.Min;

	public bool enable { get; private set; }

	public SkillCondition triggerCondition { get; private set; }

	protected Unit executor => skill.executor;

	public bool hasCondition => triggerCondition != null;

	public uint MaxStore => 3u;

	public void Initialize(Skill rSkill, TriggerConfig rConfig)
	{
		skill = rSkill;
		_priority = rConfig.priority;
		triggerPart = rConfig.triggerPart;
		SkillConditionConfig condition = rConfig.condition;
		if (condition != null)
		{
			SkillCondition skillCondition = ClassPool.Get<SkillCondition>();
			skillCondition.Initialize(rSkill, condition);
			skillCondition.CheckFormula = rConfig.condition.formulaID;
			triggerCondition = skillCondition;
		}
		OnInitialize(rSkill, rConfig);
	}

	public void Enable()
	{
		if (!enable)
		{
			enable = true;
			OnEnable();
		}
	}

	public void Disable()
	{
		if (!enable)
		{
			return;
		}
		enable = false;
		if (_listenerID.Count > 0)
		{
			foreach (int item in _listenerID)
			{
				executor.battle.playCtrl.triggerCtrl.RemoveListener(item);
			}
		}
		_listenerID.Clear();
		OnDisable();
	}

	public void Dispose()
	{
		Disable();
	}

	public SkillPart GetTriggerPart(SelectParam input)
	{
		if (triggerCondition == null)
		{
			skill.partsDict.TryGetValue(triggerPart, out var value);
			return value;
		}
		return triggerCondition.GetExecute(input);
	}

	protected void AddListener(EBattleTriggerType eventType, Action handler)
	{
		_listenerID.Add(executor.battle.playCtrl.triggerCtrl.AddListener(eventType, _priority, CreateEvent(handler)));
	}

	protected void AddListener<T>(EBattleTriggerType eventType, Action<T> handler)
	{
		_listenerID.Add(executor.battle.playCtrl.triggerCtrl.AddListener(eventType, _priority, CreateEvent(handler)));
	}

	protected void AddListener<T1, T2>(EBattleTriggerType eventType, Action<T1, T2> handler)
	{
		_listenerID.Add(executor.battle.playCtrl.triggerCtrl.AddListener(eventType, _priority, CreateEvent(handler)));
	}

	protected void AddListener<T1, T2, T3>(EBattleTriggerType eventType, Action<T1, T2, T3> handler)
	{
		_listenerID.Add(executor.battle.playCtrl.triggerCtrl.AddListener(eventType, _priority, CreateEvent(handler)));
	}

	protected void AddListener<T1, T2, T3, T4>(EBattleTriggerType eventType, Action<T1, T2, T3, T4> handler)
	{
		_listenerID.Add(executor.battle.playCtrl.triggerCtrl.AddListener(eventType, _priority, CreateEvent(handler)));
	}

	private Action CreateEvent(Action handler)
	{
		return Action;
		void Action()
		{
			if (CheckTrigger())
			{
				handler?.Invoke();
			}
		}
	}

	private Action<T1> CreateEvent<T1>(Action<T1> handler)
	{
		return Action;
		void Action(T1 x)
		{
			if (CheckTrigger())
			{
				handler?.Invoke(x);
			}
		}
	}

	private Action<T1, T2> CreateEvent<T1, T2>(Action<T1, T2> handler)
	{
		return Action;
		void Action(T1 x, T2 y)
		{
			if (CheckTrigger())
			{
				handler?.Invoke(x, y);
			}
		}
	}

	private Action<T1, T2, T3> CreateEvent<T1, T2, T3>(Action<T1, T2, T3> handler)
	{
		return Action;
		void Action(T1 x, T2 y, T3 z)
		{
			if (CheckTrigger())
			{
				handler?.Invoke(x, y, z);
			}
		}
	}

	private Action<T1, T2, T3, T4> CreateEvent<T1, T2, T3, T4>(Action<T1, T2, T3, T4> handler)
	{
		return Action;
		void Action(T1 x, T2 y, T3 z, T4 w)
		{
			if (CheckTrigger())
			{
				handler?.Invoke(x, y, z, w);
			}
		}
	}

	protected bool CheckTrigger()
	{
		if (!enable || executor == null || executor.removed || executor.battle == null)
		{
			return false;
		}
		CustomPropertyComponent component = executor.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		if (component != null && component.GetProperty<int>(ECustomProperty.ForbidTriggerSkill) > 0 && skill.config.ForceTrigger != 1)
		{
			return false;
		}
		return true;
	}

	protected virtual void OnInitialize(Skill skill, TriggerConfig config)
	{
	}

	protected virtual void OnEnable()
	{
	}

	protected virtual void OnDisable()
	{
	}

	protected void OnTrigger(SelectParam rVirtualInput, object param = null)
	{
		skill.Trigger(this, rVirtualInput, param);
	}

	public virtual void OnReset()
	{
		if (enable)
		{
			Disable();
		}
		else if (_listenerID.Count > 0)
		{
			foreach (int item in _listenerID)
			{
				executor.battle.playCtrl.triggerCtrl.RemoveListener(item);
			}
			_listenerID.Clear();
		}
		enable = false;
		skill = null;
		triggerPart = 0L;
		_priority = 0;
		if (triggerCondition != null)
		{
			ClassPool.Put(triggerCondition);
			triggerCondition = null;
		}
	}

	public virtual void Free()
	{
		ClassPool.Put(this);
	}
}
