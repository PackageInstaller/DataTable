using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class WorldItemBehaviourBaseV2 : MonoBehaviour, IItemPerform, IItemPerformUpdate
{
	protected bool m_IsPlaying;

	public bool IsPlaying => m_IsPlaying;

	public virtual bool NeedPreTick => false;

	public virtual void Init(WorldItemDataAggregate dataAggregate)
	{
	}

	public virtual void Dispose()
	{
	}

	public virtual void PreTick(float deltaTime)
	{
	}

	public virtual void Tick(float deltaTime)
	{
	}

	public virtual void Pause()
	{
	}

	public virtual void Resume()
	{
	}

	public virtual void Play(string performName)
	{
	}

	public virtual void Stop(string performName)
	{
	}

	public virtual void StopAll()
	{
	}

	public virtual bool HasPerform(string performName)
	{
		return false;
	}

	public virtual string GetCurrentPerform()
	{
		return string.Empty;
	}

	public virtual void SetSpeed(float speed)
	{
	}

	public virtual void SetNormalizedTime(string performName, float normalizedTime)
	{
	}
}
public abstract class WorldItemBehaviourBaseV2<TPerformance> : WorldItemBehaviourBaseV2 where TPerformance : WorldItemPerformanceBase
{
	[SerializeField]
	protected List<TPerformance> m_Performs = new List<TPerformance>();

	protected readonly Dictionary<string, TPerformance> m_PerformDict = new Dictionary<string, TPerformance>();

	protected string m_CurrentPerformName = string.Empty;

	protected float m_Speed = 1f;

	protected float m_DelayTimer;

	protected float m_PassTime;

	protected float m_Duration;

	protected float m_EndTime;

	protected WorldItemDataAggregate m_DataAggregate;

	public string CurrentStateName => m_CurrentPerformName;

	public override void Init(WorldItemDataAggregate dataAggregate)
	{
		m_DataAggregate = dataAggregate;
		BuildStateMap();
		ResetRuntime();
	}

	public override void Dispose()
	{
		ResetRuntime();
	}

	public sealed override void PreTick(float deltaTime)
	{
		if (m_IsPlaying && !(m_DelayTimer > 0f))
		{
			OnPreTick(deltaTime * m_Speed);
		}
	}

	protected virtual void OnPreTick(float deltaTime)
	{
	}

	public sealed override void Tick(float deltaTime)
	{
		if (m_IsPlaying)
		{
			if (m_DelayTimer > 0f)
			{
				m_DelayTimer -= deltaTime;
			}
			else
			{
				OnTick(deltaTime * m_Speed);
			}
		}
	}

	protected virtual void OnTick(float deltaTime)
	{
	}

	public override void Pause()
	{
	}

	public override void Resume()
	{
	}

	public sealed override void Play(string performName)
	{
		if (TryGetPerform(performName, out var perform))
		{
			m_CurrentPerformName = perform.performanceName;
			m_DelayTimer = Mathf.Max(0f, perform.delay);
			m_IsPlaying = true;
			OnPlay(perform);
		}
	}

	protected virtual void OnPlay(TPerformance perform)
	{
	}

	public sealed override void Stop(string performName)
	{
		if (string.IsNullOrEmpty(performName) || string.Equals(performName, m_CurrentPerformName, StringComparison.Ordinal))
		{
			m_IsPlaying = false;
			m_DelayTimer = 0f;
			OnStop(performName);
		}
	}

	protected virtual void OnStop(string performName)
	{
	}

	public override void StopAll()
	{
	}

	public override bool HasPerform(string performName)
	{
		if (!string.IsNullOrEmpty(performName))
		{
			return m_PerformDict.ContainsKey(performName);
		}
		return false;
	}

	public override string GetCurrentPerform()
	{
		return m_CurrentPerformName;
	}

	public override void SetSpeed(float speed)
	{
		m_Speed = speed;
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
	}

	protected void BuildStateMap()
	{
		m_PerformDict.Clear();
		for (int i = 0; i < m_Performs.Count; i++)
		{
			TPerformance val = m_Performs.get_Item(i);
			if (val != null && !string.IsNullOrEmpty(val.performanceName))
			{
				m_PerformDict.set_Item(val.performanceName, val);
			}
		}
	}

	protected bool TryGetPerform(string performName, out TPerformance perform)
	{
		if (m_PerformDict.TryGetValue(performName, out perform))
		{
			return true;
		}
		return m_PerformDict.TryGetValue(performName, out perform);
	}

	protected virtual void ResetRuntime()
	{
		m_CurrentPerformName = string.Empty;
		m_IsPlaying = false;
		m_Speed = 1f;
		m_DelayTimer = 0f;
		m_PassTime = 0f;
		m_Duration = 0f;
		m_EndTime = 0f;
	}
}
