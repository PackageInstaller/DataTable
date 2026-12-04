using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class DispatchMarshal : IDispatchMarshal, IResetable
{
	private GlobalCombatParam m_GlobalCombatParam;

	private Dictionary<IDispatchRole, int> m_ScoreMap;

	private AIDispatchSingletonComponent Data;

	private World m_World;

	private uint m_CachePlayerId;

	public Entity? CachePlayer
	{
		get
		{
			Entity entity = m_World.GetEntity(m_CachePlayerId);
			if (entity == null)
			{
				m_CachePlayerId = AIDispatchUtility.GetFirstPlayer(m_World);
				entity = m_World.GetEntity(m_CachePlayerId);
			}
			return entity;
		}
	}

	public void InitMarshal(World world, AIDispatchSingletonComponent inData)
	{
		m_World = world;
		Data = inData;
		m_GlobalCombatParam = Data.GlobalCombatParam;
		m_ScoreMap = CollectionPool<Dictionary<IDispatchRole, int>, KeyValuePair<IDispatchRole, int>>.Get();
	}

	public void Reset()
	{
		CollectionPool<Dictionary<IDispatchRole, int>, KeyValuePair<IDispatchRole, int>>.Release(m_ScoreMap);
	}

	public void DispatchRoleAndFireAuth(List<IDispatchRole> dispatchRoles)
	{
		List<IDispatchRole> fireAuthRoles = FilterFireAuthRole(dispatchRoles);
		DispatchFireAuth(fireAuthRoles);
	}

	private void DispatchRole(List<IDispatchRole> dispatchRoles)
	{
		int num = 0;
		if (num >= dispatchRoles.Count)
		{
			return;
		}
		int num2 = math.min(dispatchRoles.Count, m_GlobalCombatParam.EngagerCount);
		for (int i = 0; i < num2; i++)
		{
			dispatchRoles[num + i].OverrideRole(EAIBattleRole.Engager);
		}
		num += num2;
		if (num < dispatchRoles.Count)
		{
			for (int j = 0; j < dispatchRoles.Count - num; j++)
			{
				dispatchRoles[num + j].OverrideRole(EAIBattleRole.Engager);
			}
		}
	}

	private void DispatchFireAuth(List<IDispatchRole> fireAuthRoles)
	{
		if (fireAuthRoles.Count > 0)
		{
			float num = m_GlobalCombatParam.MaxAttackNum;
			_ = m_GlobalCombatParam.MaxFireNum;
			for (int i = 0; (float)i < num && i < fireAuthRoles.Count; i++)
			{
				fireAuthRoles[i].AddRole(EAIBattleRole.FireAuth);
			}
		}
	}

	private void AddScoreStep(List<IDispatchRole> dispatchRoles, Comparison<IDispatchRole> comparison)
	{
		dispatchRoles.Sort(comparison);
		int num = 0;
		foreach (IDispatchRole dispatchRole in dispatchRoles)
		{
			num++;
			m_ScoreMap[dispatchRole] += num;
		}
	}

	private List<IDispatchRole> FilterFireAuthRole(List<IDispatchRole> originDispatchRoles)
	{
		List<IDispatchRole> list = new List<IDispatchRole>();
		if (originDispatchRoles.Count <= 0)
		{
			return list;
		}
		float3 x = float3.zero;
		float3 float5 = float3.zero;
		if (CachePlayer != null)
		{
			float5 = CachePlayer.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			x = math.mul(quaternion.Euler(CachePlayer.GetComponent<TransformRotationComponent, Game>().LogicRotation), float3.forward);
		}
		foreach (IDispatchRole originDispatchRole in originDispatchRoles)
		{
			if (originDispatchRole != null)
			{
				Entity ownerEntity = originDispatchRole.DispatchComponent.OwnerEntity;
				float3 logicPosition = ownerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
				math.dot(x, math.normalize(logicPosition - float5));
				AIReplicationStateComponent component = ownerEntity.GetComponent<AIReplicationStateComponent, Game>();
				if (component != null && component.CurrentCombatState != AICombatSate.Combat)
				{
					originDispatchRole.OverrideRole(EAIBattleRole.None);
				}
				else if (!originDispatchRole.Active)
				{
					originDispatchRole.OverrideRole(EAIBattleRole.None);
				}
				else
				{
					list.Add(originDispatchRole);
				}
			}
		}
		return list;
	}
}
