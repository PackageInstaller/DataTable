using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public class ClientMonsterEntityLODSystem : EntityLODSystem
{
	protected float3 _viewPosition = float3.zero;

	protected override uint ExecuteFrameInterval => 2u;

	public ClientMonsterEntityLODSystem()
		: base(null)
	{
		_monsterMatcher = Matcher.AllOfTags(1003);
		_roleShowVisualMatcher = Matcher.AnyOfTags(46);
	}

	public override void OnInitialize()
	{
		ConfigureLOD(EntityLODLevel.High, 35f, 1u, 30, 0.2f);
		ConfigureLOD(EntityLODLevel.Medium, 60f, 2u, 50, 0.5f);
		ConfigureLOD(EntityLODLevel.Low, 100f, 4u, 100, 1f);
		ConfigureLOD(EntityLODLevel.Inactive, 110f, 8u, 100, 1f);
		_lodDistanceSqrForNormal = _lodDistanceForNormal * _lodDistanceForNormal;
		_lodDistanceSqrForElite = _lodDistanceForElite * _lodDistanceForElite;
	}

	public override bool OnExecute(World world)
	{
		if (!base.OnExecute(world))
		{
			return false;
		}
		if (!UpdateViewPosition(world))
		{
			return false;
		}
		Entity[] entities = m_Context.GetEntities(_monsterMatcher);
		CheckProcessWillRemoveMonster(world);
		UpdateLODDensity();
		Entity[] array = entities;
		foreach (Entity monster in array)
		{
			ProcessMonsterLOD(world, _viewPosition, monster, world.CommandFrame, _mLODProfilerData);
		}
		return true;
	}

	private bool UpdateViewPosition(World world)
	{
		if (Camera.main != null)
		{
			Vector3 position = Camera.main.transform.position;
			_viewPosition = new float3(position.x, position.y, position.z);
			return true;
		}
		Entity[] entities = m_Context.GetEntities(_roleShowVisualMatcher);
		if (entities.Length != 0)
		{
			TransformPositionComponent component = entities[0].GetComponent<TransformPositionComponent>();
			if (component != null)
			{
				_viewPosition = component.LogicPosition;
				return true;
			}
		}
		_viewPosition = float3.zero;
		return false;
	}

	private void ProcessMonsterLOD(World world, float3 checkPos, Entity monster, uint curCommandFrame, LODProfilerData lodProfilerData)
	{
		if (!PawnUtil.IsAlive(monster))
		{
			RemoveFromActiveList(world, monster);
			return;
		}
		if (monster.HasTag(50))
		{
			AddToActiveList(world, monster);
			UpdateLODState(world, monster, EntityLODLevel.High);
			return;
		}
		float num = math.distancesq(monster.GetComponent<TransformPositionComponent>().LogicPosition, checkPos);
		float num2 = (monster.HasTag(1016) ? _lodDistanceSqrForElite : _lodDistanceSqrForNormal);
		bool flag = num <= num2;
		EntityLODLevel newLevel = CalculateLODLevel(monster, num);
		bool flag2 = UpdateLODState(world, monster, newLevel);
		if (flag & flag2)
		{
			AddToActiveList(world, monster);
		}
		else
		{
			RemoveFromActiveList(world, monster);
		}
	}
}
