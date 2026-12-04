#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class InitRoleReactiveSystem : ReactiveSystemBase<Game>
{
	protected override void OnCreate()
	{
		Log.Publish("[InitRoleReactiveSystem] OnCreate");
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		monitors += GetContext<Game>().GetGroup(allPawnNotOBMatcher).OnAdded(Process);
	}

	protected void Process(List<Entity> entities)
	{
		World world = GetWorld();
		for (int i = 0; i < entities.Count; i++)
		{
			Entity entity = entities[i];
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
			RoleInfo roleInfo = component.RoleDatas.get_Item(component.initRoleIndex);
			if (EntitySpawnUtil.SpawnRoleEntity(world, roleInfo, entity.ID, component7.GroupId, component4.PlayerId, component2.LogicPosition, component3.LogicRotation, logicRotation, isShow: true, out Entity roleEntity))
			{
				component5.RoleEntityIds.set_Item(component.initRoleIndex, roleEntity.ID);
				PlayerCurrentRoleComponent component8 = entity.GetComponent<PlayerCurrentRoleComponent, Game>();
				if (world.IsStandalone)
				{
					component8.SetAndSimulateOnRepCurrentRoleEntityId(world, roleEntity.ID);
				}
				else
				{
					component8.CurrentRoleEntityId = roleEntity.ID;
					SetCommunityItem(roleEntity);
				}
				Log.Publish($"[InitRoleReactiveSystem] OnCreate roleId {roleInfo.RoleId}  roleEntityId {roleEntity} PlayerEntitId:{entity.ID}");
			}
			else
			{
				Log.Error($"[InitRoleReactiveSystem] OnCreate roleId {roleInfo.RoleId}  roleEntityId {roleEntity} PlayerEntitId:{entity.ID} NULL");
			}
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
