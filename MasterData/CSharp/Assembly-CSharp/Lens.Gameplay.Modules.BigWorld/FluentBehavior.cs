using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class FluentBehavior : IClass
{
	private EntityAction m_curAction;

	public bool Started { get; set; }

	public bool Abandoned { get; set; }

	protected Queue<EntityAction> m_actions { get; set; } = new Queue<EntityAction>();

	protected EntityHandle m_entity { get; set; }

	protected FluentBlackBoard m_blackBoard { get; set; }

	public FluentBlackBoard blackBoard => m_blackBoard;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual bool IsFinished()
	{
		return m_actions.Count == 0;
	}

	public virtual void Initialize(EntityHandle aliveEntity)
	{
		m_entity = aliveEntity;
		m_blackBoard = ClassManager.Get<FluentBlackBoard>();
	}

	public virtual void OnStart()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (m_actions.Count == 0)
		{
			return;
		}
		Enumerator<EntityAction> enumerator = m_actions.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Initialize(m_entity, m_blackBoard);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_curAction = m_actions.Peek();
		m_curAction.OnEnter();
	}

	public virtual void OnFinish()
	{
		if (Macro.log)
		{
			LogManager.Log("[" + GetType().Name + "] - 结束");
		}
	}

	public virtual void OnUpdate()
	{
		if (m_actions.Count == 0)
		{
			return;
		}
		if (m_curAction == null)
		{
			m_curAction = m_actions.Peek();
		}
		m_curAction.OnUpdate();
		while (m_curAction.IsFinished())
		{
			m_curAction.OnEnd();
			m_actions.Dequeue();
			ClassManager.Free(m_curAction);
			m_curAction = null;
			if (m_actions.Count != 0)
			{
				m_curAction = m_actions.Peek();
				m_curAction.OnEnter();
				continue;
			}
			break;
		}
	}

	public virtual void OnReset()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		m_curAction = null;
		if (m_actions.Count > 0)
		{
			Enumerator<EntityAction> enumerator = m_actions.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ClassManager.Free(enumerator.Current);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		ClassManager.Free(m_blackBoard);
		m_actions.Clear();
		Started = false;
		Abandoned = false;
	}

	public void Interrupt()
	{
		if (m_curAction != null)
		{
			m_curAction.Interrupt();
		}
	}
}
