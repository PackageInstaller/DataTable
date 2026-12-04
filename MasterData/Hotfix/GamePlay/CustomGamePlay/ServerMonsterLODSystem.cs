using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class ServerMonsterLODSystem : EntityLODSystem
{
	protected List<float3> _mainPlayerPositions = new List<float3>();

	protected override uint ExecuteFrameInterval => 4u;

	public ServerMonsterLODSystem()
		: base(null)
	{
		_monsterMatcher = Matcher.AllOfTags(1003);
		_roleShowVisualMatcher = Matcher.AnyOfTags(46);
	}

	public override void OnInitialize()
	{
		ConfigureLOD(EntityLODLevel.High, 40f, 1u, 30, 0.2f);
		ConfigureLOD(EntityLODLevel.Medium, 60f, 3u, 50, 0.5f);
		ConfigureLOD(EntityLODLevel.Low, 80f, 5u, 100, 1f);
		ConfigureLOD(EntityLODLevel.Inactive, 100f, 5u, 100, 1f);
		_lodDistanceSqrForNormal = _lodDistanceForNormal * _lodDistanceForNormal;
		_lodDistanceSqrForElite = _lodDistanceForElite * _lodDistanceForElite;
	}

	public override bool OnExecute(World world)
	{
		if (!base.OnExecute(world))
		{
			return false;
		}
		CheckProcessWillRemoveMonster(world);
		if (!UpdatePlayerPositions(world))
		{
			return false;
		}
		Entity[] entities = m_Context.GetEntities(_monsterMatcher);
		UpdateLODDensity();
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			if (PawnUtil.IsAlive(entity))
			{
				if (entity.HasTag(50))
				{
					AddToActiveList(world, entity);
					UpdateLODState(world, entity, EntityLODLevel.High);
				}
				else
				{
					float minDistanceSqr = GetMinDistanceSqr(entity);
					ProcessMonsterLOD_Optimized(world, entity, minDistanceSqr);
				}
			}
		}
		return true;
	}

	private bool UpdatePlayerPositions(World world)
	{
		_mainPlayerPositions.Clear();
		Entity[] entities = m_Context.GetEntities(_roleShowVisualMatcher);
		if (entities.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < entities.Length; i++)
		{
			TransformPositionComponent component = entities[i].GetComponent<TransformPositionComponent>();
			if (component != null)
			{
				_mainPlayerPositions.Add(component.LogicPosition);
			}
		}
		return _mainPlayerPositions.Count > 0;
	}

	private float GetMinDistanceSqr(Entity monster)
	{
		float num = float.MaxValue;
		float3 logicPosition = monster.GetComponent<TransformPositionComponent>().LogicPosition;
		int count = _mainPlayerPositions.Count;
		for (int i = 0; i < count; i++)
		{
			float num2 = math.distancesq(logicPosition, _mainPlayerPositions[i]);
			if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	private void ProcessMonsterLOD_Optimized(World world, Entity monster, float minSqrDist)
	{
		float num = (monster.HasTag(1016) ? _lodDistanceSqrForElite : _lodDistanceSqrForNormal);
		if (minSqrDist <= num)
		{
			EntityLODLevel newLevel = CalculateLODLevel(monster, minSqrDist);
			if (UpdateLODState(world, monster, newLevel))
			{
				AddToActiveList(world, monster);
				return;
			}
		}
		RemoveFromActiveList(world, monster);
	}
}
