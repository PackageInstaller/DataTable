using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemDisplaceBehavior : WorldItemBehaviorBase, IItemBeforeUpdate
{
	private Vector3 m_TargetPosition;

	private Vector3 m_StartPosition;

	private float m_PassTime;

	private float m_NeedTime;

	private WorldItemDisplaceState m_RunningState;

	private Dictionary<string, WorldItemDisplaceState> m_StateDict = new Dictionary<string, WorldItemDisplaceState>();

	public List<WorldItemDisplaceState> m_States = new List<WorldItemDisplaceState>();

	public override void Init()
	{
		base.Init();
		foreach (WorldItemDisplaceState state in m_States)
		{
			m_StateDict.set_Item(state.stateName, state);
		}
	}

	public override void Reset()
	{
		base.Reset();
		m_StateDict.Clear();
	}

	public void PreTick(float deltaTime)
	{
		if (m_RunningState == null)
		{
			return;
		}
		if (m_PassTime >= m_NeedTime)
		{
			if (m_RunningState.displaceType == EWorldItemDisplaceType.PingPong)
			{
				Vector3 targetPosition = m_TargetPosition;
				Vector3 startPosition = m_StartPosition;
				m_StartPosition = targetPosition;
				m_TargetPosition = startPosition;
				m_PassTime = 0f;
			}
		}
		else
		{
			m_PassTime += deltaTime;
			float alpha = GetAlpha(m_PassTime, m_NeedTime, m_RunningState.speedType);
			transform.localPosition = Vector3.Lerp(m_StartPosition, m_TargetPosition, alpha);
		}
	}

	public override void Play(string stateName)
	{
		base.Play(stateName);
		WorldItemDisplaceState worldItemDisplaceState = (m_RunningState = GetState(stateName));
		if (worldItemDisplaceState == null)
		{
			return;
		}
		m_StartPosition = transform.localPosition;
		m_PassTime = 0f;
		if (worldItemDisplaceState.targetType == EWorldItemDisplaceTargetType.Distance)
		{
			m_TargetPosition = m_StartPosition + worldItemDisplaceState.moveAxis.normalized * worldItemDisplaceState.moveDistance;
			if (worldItemDisplaceState.moveDistance == 0f)
			{
				m_NeedTime = 0f;
			}
			else
			{
				m_NeedTime = Mathf.Abs(worldItemDisplaceState.moveDistance / worldItemDisplaceState.speed);
			}
			return;
		}
		m_TargetPosition = worldItemDisplaceState.targetPosition;
		float magnitude = (m_TargetPosition - m_StartPosition).magnitude;
		if (magnitude == 0f)
		{
			m_NeedTime = 0f;
		}
		else
		{
			m_NeedTime = magnitude / worldItemDisplaceState.speed;
		}
	}

	public override IEnumerable<string> GetAllStateName()
	{
		for (int i = 0; i < m_States.Count; i++)
		{
			yield return m_States.get_Item(i).stateName;
		}
	}

	private WorldItemDisplaceState GetState(string stateName)
	{
		if (!m_StateDict.TryGetValue(stateName, out var value))
		{
			return null;
		}
		return value;
	}

	private float GetAlpha(float curTime, float duration, EWorldItemDisplaceSpeedType style)
	{
		if (duration <= 0f)
		{
			return 1f;
		}
		float num = Mathf.Clamp(curTime / duration, 0f, 1f);
		switch (style)
		{
		case EWorldItemDisplaceSpeedType.Linear:
			num = num;
			break;
		case EWorldItemDisplaceSpeedType.EaseIn:
			num = 1f - Mathf.Sin(MathF.PI * (1f - num) / 2f);
			break;
		case EWorldItemDisplaceSpeedType.EaseOut:
			num = Mathf.Sin(MathF.PI * num / 2f);
			break;
		case EWorldItemDisplaceSpeedType.EaseInOut:
			num = 0.5f * (Mathf.Sin(MathF.PI * (2f * num - 1f) / 2f) + 1f);
			break;
		}
		return Mathf.Clamp(num, 0f, 1f);
	}

	private WorldItemDisplaceState CustomAddStateFunction()
	{
		int num = 0;
		foreach (WorldItemDisplaceState state in m_States)
		{
			if (state.stateName.StartsWith("State") && int.TryParse(state.stateName.Replace("State", ""), out var result))
			{
				num = Math.Max(result, num);
			}
		}
		return new WorldItemDisplaceState
		{
			stateName = $"State{num + 1}"
		};
	}
}
