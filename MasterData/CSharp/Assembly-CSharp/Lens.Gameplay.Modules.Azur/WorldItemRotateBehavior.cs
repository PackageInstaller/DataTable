using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemRotateBehavior : WorldItemBehaviorBase, IItemBeforeUpdate
{
	private float m_PassTime;

	private Quaternion m_TargetRotation;

	private WorldItemRotateState m_RunningState;

	private Dictionary<string, WorldItemRotateState> m_StateDict = new Dictionary<string, WorldItemRotateState>();

	public List<WorldItemRotateState> m_States = new List<WorldItemRotateState>();

	public override void Init()
	{
		base.Init();
		foreach (WorldItemRotateState state in m_States)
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
		float passTime = m_PassTime;
		m_PassTime += deltaTime;
		if (m_RunningState.rotateType == EWorldItemRotationType.Infinite)
		{
			transform.Rotate(m_RunningState.rotateAxis, m_RunningState.speed * deltaTime);
		}
		else if (m_RunningState.rotateType == EWorldItemRotationType.FixedTime)
		{
			if (passTime < m_RunningState.rotateTime)
			{
				if (m_PassTime >= m_RunningState.rotateTime)
				{
					deltaTime = m_RunningState.rotateTime - passTime;
				}
				transform.Rotate(m_RunningState.rotateAxis, deltaTime * m_RunningState.speed);
			}
		}
		else
		{
			Quaternion localRotation = Quaternion.RotateTowards(transform.localRotation, m_TargetRotation, m_RunningState.speed * deltaTime);
			transform.localRotation = localRotation;
		}
	}

	public override void Play(string stateName)
	{
		base.Play(stateName);
		WorldItemRotateState worldItemRotateState = (m_RunningState = GetState(stateName));
		m_PassTime = 0f;
		if (worldItemRotateState != null)
		{
			if (worldItemRotateState.rotateType == EWorldItemRotationType.AbsoluteAngle)
			{
				m_TargetRotation = Quaternion.Euler(worldItemRotateState.rotateAngle * worldItemRotateState.rotateAxis);
			}
			else if (worldItemRotateState.rotateType == EWorldItemRotationType.RelativeAngle)
			{
				m_TargetRotation = transform.localRotation * Quaternion.Euler(worldItemRotateState.rotateAngle * worldItemRotateState.rotateAxis);
			}
		}
	}

	public override IEnumerable<string> GetAllStateName()
	{
		for (int i = 0; i < m_States.Count; i++)
		{
			yield return m_States.get_Item(i).stateName;
		}
	}

	protected void PlayState()
	{
		if (m_States.Count > 0)
		{
			int index = 0;
			if (m_RunningState != null)
			{
				index = m_States.IndexOf(m_RunningState);
				index = (index + 1) % m_States.Count;
			}
			WorldItemRotateState worldItemRotateState = m_States.get_Item(index);
			Play(worldItemRotateState.stateName);
		}
	}

	private WorldItemRotateState GetState(string stateName)
	{
		if (!m_StateDict.TryGetValue(stateName, out var value))
		{
			return null;
		}
		return value;
	}

	private WorldItemRotateState CustomAddStateFunction()
	{
		int num = 0;
		foreach (WorldItemRotateState state in m_States)
		{
			if (state.stateName.StartsWith("State") && int.TryParse(state.stateName.Replace("State", ""), out var result))
			{
				num = Math.Max(result, num);
			}
		}
		return new WorldItemRotateState
		{
			stateName = $"State{num + 1}"
		};
	}
}
