#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class InitAllRoleReactiveSystem : ReactiveSystemBase<Game>
{
	protected override void OnCreate()
	{
		Log.Publish("[InitAllRoleReactiveSystem] OnCreate");
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		monitors += GetContext<Game>().GetGroup(allPawnNotOBMatcher).OnAdded(Process);
	}

	protected void Process(List<Entity> entities)
	{
		World world = GetWorld();
		Log.Publish($"[InitAllRoleReactiveSystem] monitors  OnCreate Process:entities Count:{entities.Count}");
		for (int i = 0; i < entities.Count; i++)
		{
			Entity entity = entities[i];
			if (entity.HasTag(4))
			{
				Log.Error($"[InitAllRoleReactiveSystem] monitors  OnCreate Process:but pawnEntity {entity.ID} HasTag((int)GameTagEnum.OBPlayerPawnTag");
				continue;
			}
			PlayerRoleConfigComponent component = entity.GetComponent<PlayerRoleConfigComponent, Game>();
			TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
			TransformRotationComponent component3 = entity.GetComponent<TransformRotationComponent, Game>();
			PlayerIdComponent component4 = entity.GetComponent<PlayerIdComponent, Game>();
			PlayerRoleComponent component5 = entity.GetComponent<PlayerRoleComponent, Game>();
			PlayerBDDataComponent component6 = entity.GetComponent<PlayerBDDataComponent, Game>();
			PlayerPropertyAvartarComponent component7 = entity.GetComponent<PlayerPropertyAvartarComponent, Game>();
			for (int j = 0; j < component.RoleDatas.Count; j++)
			{
				component5.RoleEntityIds.Add(0u);
				component6.RoleBDGrooveList.Add(0);
			}
			float3 logicRotation = component3.LogicRotation;
			for (int k = 0; k < component.RoleDatas.Count; k++)
			{
				RoleInfo roleInfo = component.RoleDatas.get_Item(k);
				if (roleInfo.RoleId == 0)
				{
					continue;
				}
				bool flag = k == component.initRoleIndex;
				if (EntitySpawnUtil.SpawnRoleEntity(world, roleInfo, entity.ID, component7.GroupId, component4.PlayerId, component2.LogicPosition, component3.LogicRotation, logicRotation, flag, out Entity roleEntity))
				{
					component5.RoleEntityIds.set_Item(k, roleEntity.ID);
					PlayerCurrentRoleComponent component8 = entity.GetComponent<PlayerCurrentRoleComponent, Game>();
					if (world.IsStandalone)
					{
						component8.SetAndSimulateOnRepCurrentRoleEntityId(world, roleEntity.ID);
					}
					else if (flag)
					{
						component8.CurrentRoleEntityId = roleEntity.ID;
						SetCommunityItem(roleEntity);
					}
				}
				Log.Publish($"[InitAllRoleReactiveSystem] OnCreate roleId {roleInfo.RoleId}  roleEntityId {roleEntity} PlayerEntitId:{entity.ID}");
			}
			SetRoleSharedProperty(world, component5);
			AfterRoleInitializeInServer(world, entity, component4.PlayerId);
		}
	}

	private void SetRoleSharedProperty(World world, PlayerRoleComponent roleComponent)
	{
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < roleComponent.RoleEntityIds.Count; i++)
		{
			Entity entity = world.GetEntity(roleComponent.RoleEntityIds.get_Item(i));
			if (entity != null && entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorRole combatActorRole)
			{
				combatActorRole.InitializeRoleGradeProperty(out var hpMax, out var armorMax);
				num += hpMax;
				num2 += armorMax;
			}
		}
		for (int j = 0; j < roleComponent.RoleEntityIds.Count; j++)
		{
			Entity entity2 = world.GetEntity(roleComponent.RoleEntityIds.get_Item(j));
			if (entity2 != null && entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorRole combatActorRole2)
			{
				combatActorRole2.OverrideSharedProperty(num, num2);
			}
		}
	}

	protected virtual void AfterRoleInitializeInServer(World world, Entity entity, uint playerId)
	{
		TeamUtils.CheckTeamAliveOrDeadCount(world, entity.GetComponent<PlayerCurrentRoleComponent, Game>().CurrentRoleEntityId);
		if (playerId != 0)
		{
			TrackingUtils.TryMarkBHPvERoomIn(world, entity);
		}
	}

	private void SetCommunityItem(Entity roleEntity)
	{
		World world = GetWorld();
		if (world == null || roleEntity == null)
		{
			return;
		}
		Dictionary<int, int> awardedCommunityItemDic = LevelUtils.GetAwardedCommunityItemDic(world);
		if (awardedCommunityItemDic == null)
		{
			return;
		}
		uint iD = roleEntity.ID;
		foreach (KeyValuePair<int, int> item in awardedCommunityItemDic)
		{
			BackPackUtils.ChangeBackPackItemToEntity(world, iD, EBackPackItemType.Item, item.Key, item.Value, EEnterBackPackWay.Reissue);
		}
	}
}
