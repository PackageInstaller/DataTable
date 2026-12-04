using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg;

namespace CSnap.Client;

public class ClientEntityVFXUpdateSystem : MonoUpdateSystemBase<Game>
{
	public ClientEntityVFXUpdateSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, RoleVFXControllerComponent>.value);
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState == EConnectionState.Connected)
		{
			World world = GetWorld();
			Entity[] entities = m_Context.GetEntities(m_Matcher);
			UpdateEntitiesVFX(world, entities, deltaTime);
		}
	}

	private void UpdateEntitiesVFX(World world, Entity[] entities, float deltaTime)
	{
		foreach (Entity entity in entities)
		{
			RoleVFXControllerComponent component = entity.GetComponent<RoleVFXControllerComponent, Game>();
			UpdateRoleAlpha(world, entity, component);
			UpdateTrailingVFXState(world, entity, component);
			UpdateVFXAnim(world, entity, component);
		}
	}

	private void UpdateRoleAlpha(World world, Entity entity, RoleVFXControllerComponent roleVFXInfoComp)
	{
		float roleAlpha = GetRoleAlpha(world, entity, roleVFXInfoComp);
		SetRoleAlpha(entity, roleVFXInfoComp, roleAlpha);
	}

	private float GetRoleAlpha(World world, Entity entity, RoleVFXControllerComponent roleVFXInfoComp)
	{
		roleVFXInfoComp.AnimationCurveMap.TryGetValue(EAnimCurveType.RoleAlpha, out var value);
		if (value == null)
		{
			return 1f;
		}
		if (!CameraUtil.IsCameraOwnerEntity(world, entity.ID))
		{
			return 1f;
		}
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
		if (currentWeaponEntity == null)
		{
			return 1f;
		}
		if (WeaponStateUtil.GetWeaponIsInGeneralAdsState(currentWeaponEntity))
		{
			return 0f;
		}
		CameraControllerComponent component = entity.GetComponent<CameraControllerComponent, Game>();
		if (component == null)
		{
			return 1f;
		}
		if (component.IsCameraDistanceInit)
		{
			float currentCameraDistance = component.CurrentCameraDistance;
			return value.Evaluate(currentCameraDistance);
		}
		return 1f;
	}

	private void SetRoleAlpha(Entity entity, RoleVFXControllerComponent roleVFXControllerComponent, float targetAlpha)
	{
		if (math.abs(roleVFXControllerComponent.TargetRoleAlpha - targetAlpha) > 0.01f)
		{
			roleVFXControllerComponent.TargetRoleAlpha = targetAlpha;
			entity.ModifyComponent<RoleVFXControllerComponent, Game>(1);
		}
	}

	private void UpdateTrailingVFXState(World world, Entity entity, RoleVFXControllerComponent roleVFXControllerComponent)
	{
		if (entity == null)
		{
			return;
		}
		if (!entity.IsAutonomousEntity(world) && !TeamUtils.IsLocalTeamMate(world, entity))
		{
			SetTrailingVFXState(entity, roleVFXControllerComponent, TrailingVFXState.Disable);
			return;
		}
		AnimationDataComponent component = entity.GetComponent<AnimationDataComponent, Game>();
		bool flag = component.mVisibleState == IVisibleProxy.VisibleState.Visible && component.distanceLOD < 2;
		if (flag)
		{
			float3 actualVelocity = entity.GetComponent<VelocityComponent, Game>().ActualVelocity;
			if (math.length(actualVelocity) < 0.1f)
			{
				flag = false;
			}
			else if (math.AngleBetween(math.mul(entity.GetComponent<TransformRotationComponent, Game>().LogicRotation.ToQuaternion().ToQuaternion(), float3.forward), actualVelocity) > (double)roleVFXControllerComponent.TrailingEffectAngleLimit)
			{
				flag = false;
			}
		}
		TrailingVFXState targetState = ((!flag) ? TrailingVFXState.Stop : TrailingVFXState.Play);
		SetTrailingVFXState(entity, roleVFXControllerComponent, targetState);
	}

	private void SetTrailingVFXState(Entity entity, RoleVFXControllerComponent roleVFXControllerComponent, TrailingVFXState targetState)
	{
		if (roleVFXControllerComponent.TargetTrailingVFXState != targetState)
		{
			roleVFXControllerComponent.TargetTrailingVFXState = targetState;
			entity.ModifyComponent<RoleVFXControllerComponent, Game>(1);
		}
	}

	private void UpdateVFXAnim(World world, Entity entity, RoleVFXControllerComponent vfxControllerComp)
	{
		foreach (KeyValuePair<EAnimCurveType, VFXPlayAnimInfo> item in vfxControllerComp.VFXPlayingAnimDict)
		{
			EAnimCurveType key = item.Key;
			float effectStartTime = item.Value.EffectStartTime;
			if (key != EAnimCurveType.None && effectStartTime != 0f)
			{
				AnimationCurve animationCurve = vfxControllerComp.AnimationCurveMap.get_Item(key);
				if (animationCurve == null)
				{
					break;
				}
				float num = world.GetService<ITimeService>(EServiceType.TimeService).CurrentTime() - effectStartTime;
				float targetValue = animationCurve.Evaluate(num);
				world.GetEntityActor<RoleEntityActor4Client>(entity).SetVFXAnimValue(key, targetValue);
				if (num >= vfxControllerComp.VFXPlayingAnimDict.get_Item(key).CachedCurveDuration)
				{
					vfxControllerComp.VFXPlayingAnimDict.get_Item(key).EffectStartTime = 0f;
				}
			}
		}
	}
}
