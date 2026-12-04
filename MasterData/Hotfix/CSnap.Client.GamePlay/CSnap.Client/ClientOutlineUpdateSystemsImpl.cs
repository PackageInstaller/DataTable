using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using cfg.common;

namespace CSnap.Client;

internal class ClientOutlineUpdateSystemsImpl
{
	public void Process(World world, Entity[] allEntities)
	{
		Entity entity = null;
		Entity entity2 = world.GetEntity(world.GetSingletonComponent<FastToolComponent>().CameraEntityId);
		if (entity2 != null)
		{
			entity = world.GetEntity(entity2.GetComponent<CameraInfoComponent>().CurrentCameraOwnerEntityId);
		}
		uint localPlayerEntityId = world.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId;
		if (entity == null)
		{
			return;
		}
		foreach (Entity entity3 in allEntities)
		{
			if (PawnUtil.IsRolePawn(entity3))
			{
				uint playerEntityId = entity3.GetComponent<RoleAvatarInfoComponent>().PlayerEntityId;
				if (entity.ID == entity3.ID || playerEntityId == localPlayerEntityId)
				{
					RoleAvatarStateComponent component = entity3.GetComponent<RoleAvatarStateComponent, Game>();
					if (component != null)
					{
						EOutlineState state = ((PawnUtil.IsDead(entity3) && component.extendVisualState == 1) ? EOutlineState.Friend : EOutlineState.Disable);
						ModifiyOutlineState(entity3, state);
					}
				}
				else
				{
					DealEntityOutline(world, entity, entity3);
				}
			}
			else if (entity3.HasTag(1025))
			{
				ModifiyOutlineState(entity3, EOutlineState.PayloadCar);
			}
		}
	}

	private void DealEntityOutline(World world, Entity cameraOwnerEntity, Entity roleEntity)
	{
		EOutlineState state = EOutlineState.Disable;
		if (TeamUtils.IsTeamMate(cameraOwnerEntity, roleEntity))
		{
			state = EOutlineState.Friend;
		}
		else
		{
			Entity playerEntityByRoleEntity = PawnUtil.GetPlayerEntityByRoleEntity(world, roleEntity);
			if (playerEntityByRoleEntity == null)
			{
				return;
			}
			if (MonoSingleton<OutLineManager>.Instance.EnemyXRayDebug)
			{
				state = EOutlineState.KillerRemind;
			}
			else if (playerEntityByRoleEntity.HasTag(51))
			{
				state = EOutlineState.KillerRemind;
			}
			else if (playerEntityByRoleEntity.HasTag(52))
			{
				state = EOutlineState.KillerRemind;
			}
			else if (GamePlayStaticUtils.GetFinalPropertyValue(world, roleEntity.ID, EPropertyEnum.WallhackMark, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f) > 0f)
			{
				state = EOutlineState.KillerRemind;
			}
		}
		ModifiyOutlineState(roleEntity, state);
	}

	private void ModifiyOutlineState(Entity targetEntity, EOutlineState state)
	{
		if (targetEntity == null)
		{
			return;
		}
		OutLineInfoComponent outLineInfoComponent = targetEntity.GetComponent<OutLineInfoComponent, Game>();
		if (outLineInfoComponent == null)
		{
			if (state == EOutlineState.Disable)
			{
				return;
			}
			outLineInfoComponent = targetEntity.AddComponent<OutLineInfoComponent, Game>(1);
		}
		outLineInfoComponent.SetOutLineState(state);
		if (outLineInfoComponent.CompareToStorageSample() && targetEntity.GetEntityActor<IEntityActor>() is IVisibleProxy visibleProxy)
		{
			visibleProxy.SetOutLine(state);
		}
	}
}
