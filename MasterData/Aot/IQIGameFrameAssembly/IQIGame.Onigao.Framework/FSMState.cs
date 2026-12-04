using System;

namespace IQIGame.Onigao.Framework;

public abstract class FSMState<TStateId, TEventId> : IDisposable where TStateId : IComparable where TEventId : IComparable
{
	public abstract TStateId stateId { get; }

	public virtual bool active { get; internal set; }

	public FSMSystem<TStateId, TEventId> fsm { get; private set; }

	internal void SetFSM(FSMSystem<TStateId, TEventId> fsm)
	{
		this.fsm = fsm;
	}

	public void ChangeState(TStateId stateId, bool force = false)
	{
		if (active || force)
		{
			fsm.ChangeState(stateId);
		}
	}

	public abstract void OnInit();

	public abstract bool IsNextStateValid(TStateId nextId);

	public abstract void OnEnter(TStateId prevStateId);

	public abstract void OnExit();

	public abstract void Dispose();

	public virtual void OnUpdate(float deltaTime)
	{
	}

	public virtual void OnEvent(TEventId eventId, params object[] args)
	{
	}
}
