using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class FluentBehaviorSystem : BaseManualUpdateSystem, ITransmit, IInactiveUpdate
{
	protected Queue<FluentBehavior> m_actions = new Queue<FluentBehavior>();

	protected EntityHandle m_entity;

	protected AliveData m_data;

	protected FluentBehavior m_curFluentBehavior;

	public override string className { get; set; } = "FluentBehaviorSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool IsUpdateOnce => false;

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override void OnReset()
	{
		m_curFluentBehavior = null;
		ClearBehaviors();
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_data = m_entity.entity.data as AliveData;
	}

	public abstract void OnTransmit(ETransmitType type, ITransmitArgs args);

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (m_actions.Count == 0)
		{
			return;
		}
		StartFluentBehavior();
		if (m_curFluentBehavior != null)
		{
			if (!m_curFluentBehavior.Started)
			{
				m_curFluentBehavior.OnStart();
				m_curFluentBehavior.Started = true;
			}
			m_curFluentBehavior.OnUpdate();
			if (m_curFluentBehavior.IsFinished())
			{
				m_curFluentBehavior.OnFinish();
				m_actions.Dequeue();
				ClassManager.Free(m_curFluentBehavior);
				m_curFluentBehavior = null;
			}
		}
	}

	private void StartFluentBehavior()
	{
		if (m_actions.Count != 0 && m_curFluentBehavior == null)
		{
			m_curFluentBehavior = m_actions.Peek();
			if (m_curFluentBehavior.Abandoned)
			{
				m_actions.Dequeue();
				ClassManager.Free(m_curFluentBehavior);
				m_curFluentBehavior = null;
				StartFluentBehavior();
			}
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		if (m_actions.Count <= 0)
		{
			return m_curFluentBehavior != null;
		}
		return true;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
		IsNeedUpdate = CheckDirty();
	}

	protected void AddBehavior(FluentBehavior behavior)
	{
		behavior.Initialize(m_entity);
		m_actions.Enqueue(behavior);
		MarkDirty();
	}

	protected void ClearBehaviors()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		m_curFluentBehavior = null;
		Enumerator<FluentBehavior> enumerator = m_actions.GetEnumerator();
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
		m_actions.Clear();
		IsNeedUpdate = false;
		m_data.SetFluentBehaviorType(EFluentBehaviorType.None);
	}

	protected void InterruptBehaviors()
	{
		if (m_curFluentBehavior != null)
		{
			m_curFluentBehavior.Interrupt();
		}
	}

	private void MarkDirty()
	{
		IsNeedUpdate = true;
	}
}
