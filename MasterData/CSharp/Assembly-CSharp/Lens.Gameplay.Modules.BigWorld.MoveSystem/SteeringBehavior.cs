using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public abstract class SteeringBehavior : IClass
{
	protected EntityHandle m_entity;

	protected DoMoveSystem m_system;

	private bool m_enabled = true;

	public bool Enabled => m_enabled;

	public bool AutoFinish { get; set; } = true;

	public int Priority { get; set; }

	public Action OnStopCallBack { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void Init(EntityHandle entity, DoMoveSystem _system)
	{
		m_entity = entity;
		m_system = _system;
		m_enabled = true;
	}

	public virtual void OnReset()
	{
		m_entity = null;
		m_system = null;
		OnStopCallBack = null;
	}

	public virtual void OnStart()
	{
	}

	public virtual void OnStop()
	{
		OnStopCallBack?.Invoke();
	}

	public virtual bool IsFinished()
	{
		return false;
	}

	public virtual void Pause()
	{
		m_enabled = false;
	}

	public virtual void Resume()
	{
		m_enabled = true;
	}

	public abstract void Decorate(DoMoveState state);
}
