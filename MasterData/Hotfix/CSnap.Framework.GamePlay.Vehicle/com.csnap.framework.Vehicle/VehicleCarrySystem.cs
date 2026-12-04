using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace com.csnap.framework.Vehicle;

public class VehicleCarrySystem : MonoUpdateSystemBase<Game>, IInitializeSystem, ISystem
{
	private float3 posOffset;

	private IMatcher mPlayerMatcher;

	private World mWorld;

	public VehicleCarrySystem()
		: base((IMatcher)null)
	{
	}

	public void Initialize()
	{
		m_Matcher = Matcher.AnyOfTags(1022);
		mPlayerMatcher = Matcher.AnyOfTags(5, 6);
	}

	public override void MonoUpdate(float deltaTime)
	{
		mWorld = GetWorld();
		if (mWorld == null)
		{
			return;
		}
		Entity[] entities = m_Context.GetGroup(m_Matcher).GetEntities();
		if (entities.Length != 0)
		{
			Entity[] array = entities;
			foreach (Entity entity in array)
			{
				MonoUpdate(entity, deltaTime);
			}
		}
	}

	protected override void MonoUpdate(Entity vehicle, float deltaTime)
	{
		if (vehicle.GetEntityActor<IEntityActor>() is IAboard aboard)
		{
			uint roleID = aboard.AboardCheck();
			CheckPlayerRole(vehicle, roleID);
			ApplyRoleMovement(vehicle);
		}
	}

	private void ApplyRoleMovement(Entity vehicle)
	{
		Entity[] entities = m_Context.GetGroup(mPlayerMatcher).GetEntities();
		foreach (Entity entity in entities)
		{
			if (entity.HasTag(27))
			{
				MoveUtil.TryMoveVehicleCarriedEntity(GetWorld(), vehicle, entity, posOffset);
			}
		}
	}

	private void CheckPlayerRole(Entity vehicle, uint roleID)
	{
		Entity[] entities = m_Context.GetGroup(mPlayerMatcher).GetEntities();
		foreach (Entity entity in entities)
		{
			if (entity.ID == roleID && Input.GetKeyDown(KeyCode.N) && !entity.HasTag(27))
			{
				GetWorld().GetSingletonComponent<GameStateComponent>().SetDisableInput(DisableInputType.VehicleCarry, b: true);
				entity.AddTag(27);
				vehicle.AddTag(28);
				entity.GetComponent<TransformPositionComponent, Game>();
				vehicle.GetComponent<TransformPositionComponent, Game>();
				posOffset = new float3(0f, 3f, 0f);
			}
			else if (Input.GetKeyDown(KeyCode.N) && entity.HasTag(27))
			{
				entity.RemoveTag(27);
				vehicle.RemoveTag(28);
				GetWorld().GetSingletonComponent<GameStateComponent>().SetDisableInput(DisableInputType.VehicleCarry, b: false);
			}
		}
	}
}
