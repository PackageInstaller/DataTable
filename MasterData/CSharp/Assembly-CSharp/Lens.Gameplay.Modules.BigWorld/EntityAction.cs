using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class EntityAction : IClass
{
	protected EntityHandle m_entity;

	protected string m_actionName { get; set; } = "";

	protected Action p_withAction { get; set; }

	protected float p_actionDelay { get; set; }

	protected float p_enterTime { get; set; }

	protected FluentBlackBoard p_blackBoard { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract bool IsFinished();

	public virtual void Initialize(EntityHandle aliveEntity, FluentBlackBoard blackBoard)
	{
		m_entity = aliveEntity;
		p_blackBoard = blackBoard;
	}

	public virtual void OnEnter()
	{
		if (Macro.log)
		{
			LogManager.Log($"{m_entity.entity.data.configName} -- {GetType()} - {TimeManager.globalTime}");
		}
		p_enterTime = TimeManager.globalTime;
	}

	public virtual void OnUpdate()
	{
		if (p_withAction != null && TimeManager.globalTime - p_enterTime > p_actionDelay)
		{
			p_withAction();
			p_withAction = null;
		}
	}

	public virtual void OnEnd()
	{
	}

	public virtual void Interrupt()
	{
	}

	public virtual void WithAction(Action _action, float delay = 0f)
	{
		p_withAction = _action;
		p_actionDelay = delay;
	}

	public virtual void OnReset()
	{
		p_withAction = null;
		p_blackBoard = null;
	}
}
