#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using GamePlay;
using cfg.common;

namespace CustomGamePlay;

public class DropItemFuncLibrary
{
	public static Dictionary<EDropItemTypeEnum, DropItemPickUp> PickUpFunc = new Dictionary<EDropItemTypeEnum, DropItemPickUp>
	{
		{
			EDropItemTypeEnum.HealthPack,
			HealthPackPickUp
		},
		{
			EDropItemTypeEnum.PassivePack,
			PassivePackPickUp
		},
		{
			EDropItemTypeEnum.ItemPack,
			ItemPackPickUp
		},
		{
			EDropItemTypeEnum.TimeCapsule,
			TimeCapsulePickUp
		},
		{
			EDropItemTypeEnum.SpecialBD,
			SpecialBDPickUp
		},
		{
			EDropItemTypeEnum.BDBox,
			BDBoxPickUp
		}
	};

	public static Dictionary<EDropItemWayEnum, DropItemWay> DropWayFunc = new Dictionary<EDropItemWayEnum, DropItemWay>
	{
		{
			EDropItemWayEnum.HUDClickGet,
			KeepPos
		},
		{
			EDropItemWayEnum.PickUpImmediately,
			PickUpImmediately
		},
		{
			EDropItemWayEnum.TargetGet,
			PickUpImmediately
		}
	};

	private static void HealthPackPickUp(World world, Entity dropItem, Entity targetEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int>? pickUpParam)
	{
		if (paramA.Count >= 1)
		{
			float num = (float)paramA[0] * 0.001f;
			ApplyHealInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyHealInfo>();
			oneObject.HealNum.ArmorNum = 0f;
			oneObject.HealNum.HealthNum = num;
			oneObject.TargetEntityId = targetEntity.ID;
			oneObject.CasterEntityId = dropItem.ID;
			oneObject.HealWay = EHealWay.Drop;
			oneObject.BDSource = default;
			GamePlayStaticUtils.ApplyHealEffectTo(world, oneObject);
		}
	}

	private static void PassivePackPickUp(World world, Entity dropItem, Entity targetEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int>? pickUpParam)
	{
		bool flag = ((paramB.Count > 0 && paramB[0] == 1) ? true : false);
		int num = ((paramB.Count > 1) ? paramB[1] : (-1));
		if (targetEntity == null)
		{
			return;
		}
		if (num != -1)
		{
			TargetFilterContext targetFilterContext = new TargetFilterContext(world, targetEntity.ID, targetEntity.ID);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(world, num, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					for (int j = 0; j < paramA.Count; j++)
					{
						int passiveGroupID = paramA[j];
						PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
						passiveGroupFromParams.CasterEntityId = targetEntity.ID;
						passiveGroupFromParams.TargetEntityID = list[i].ID;
						passiveGroupFromParams.PassiveGroupID = passiveGroupID;
						PassiveGroupFromParams pParams = passiveGroupFromParams;
						PassiveSkillUtils.AddPassiveSkillGroup(world, pParams);
					}
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
			return;
		}
		if (!flag)
		{
			foreach (int item in paramA)
			{
				if (targetEntity == null)
				{
					break;
				}
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = targetEntity.ID;
				passiveGroupFromParams.TargetEntityID = targetEntity.ID;
				passiveGroupFromParams.PassiveGroupID = item;
				PassiveGroupFromParams pParams2 = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(world, pParams2);
			}
			return;
		}
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
			.GetEntities();
		List<uint> list2 = CollectionPool<List<uint>, uint>.Get();
		foreach (Entity entity in entities)
		{
			if (entity?.GetComponent<PlayerCurrentRoleComponent, Game>() != null)
			{
				list2.Add(entity.GetComponent<PlayerCurrentRoleComponent, Game>().CurrentRoleEntityId);
			}
		}
		foreach (uint item2 in list2)
		{
			Entity entity2 = world.GetEntity(item2);
			if (entity2 == null)
			{
				continue;
			}
			foreach (int item3 in paramA)
			{
				if (targetEntity == null)
				{
					return;
				}
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = targetEntity.ID;
				passiveGroupFromParams.TargetEntityID = entity2.ID;
				passiveGroupFromParams.PassiveGroupID = item3;
				PassiveGroupFromParams pParams3 = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(world, pParams3);
			}
		}
	}

	private static void ItemPackPickUp(World world, Entity dropItem, Entity targetEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int>? pickUpParam)
	{
		if (paramA.Count != paramB.Count)
		{
			return;
		}
		for (int i = 0; i < paramA.Count; i++)
		{
			int itemId = paramA[i];
			int changeNum = paramB[i];
			if (targetEntity == null)
			{
				List<Entity> allPlayerEntity = CollectionPool<List<Entity>, Entity>.Get();
				GamePlayStaticUtils.ServerGetAllPlayerEntity(world, ref allPlayerEntity);
				foreach (Entity item in allPlayerEntity)
				{
					if (item != null)
					{
						BackPackUtils.ChangeBackPackItemToEntity(world, item.ID, EBackPackItemType.Item, itemId, changeNum, EEnterBackPackWay.DropItem);
					}
				}
				CollectionPool<List<Entity>, Entity>.Release(allPlayerEntity);
			}
			else
			{
				BackPackUtils.ChangeBackPackItemToEntity(world, targetEntity.ID, EBackPackItemType.Item, itemId, changeNum, EEnterBackPackWay.DropItem);
			}
		}
	}

	private static void TimeCapsulePickUp(World world, Entity dropItem, Entity targetEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int>? pickUpParam)
	{
		if (paramA.Count > 0)
		{
			int addTime = paramA[0];
			BackPackUtils.SetTimeCapsule(world, addTime);
		}
	}

	private static void SpecialBDPickUp(World world, Entity dropItem, Entity targetEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int>? pickUpParam)
	{
		Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(world, targetEntity);
		if (playerEntityByRole == null)
		{
			return;
		}
		DropItemNetDataComponent component = dropItem.GetComponent<DropItemNetDataComponent, Game>();
		if (component != null)
		{
			DropItemDataComponent component2 = dropItem.GetComponent<DropItemDataComponent>();
			if (BDUtils.EquipSpBD(world, playerEntityByRole, component.ActualId, out var uninstallBdId) && uninstallBdId > 0)
			{
				float3 logicPosition = targetEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
				float3 logicRotation = targetEntity.GetComponent<TransformRotationComponent, Game>().LogicRotation;
				int dropItemId = component2.DropItemId;
				(float3, EDropItemWayEnum) tuple = DropItemUtils.CheckDropPosition(world, logicPosition);
				DropItemUtils.SpawnDropItemByParam(world, logicPosition, tuple.Item1, quaternion.Euler(logicRotation), dropItemId, playerEntityByRole.ID, tuple.Item2, playerEntityByRole.ID, (int)playerEntityByRole.ID, uninstallBdId);
			}
		}
	}

	private static void BDBoxPickUp(World world, Entity dropItem, Entity targetEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int>? pickUpParam)
	{
		List<uint> list = CheckAllDropTableIdToItem(world, targetEntity.ID);
		BDConfigs bdConfigs = GameConfigManager.GetBdConfigs(world);
		foreach (uint item in list)
		{
			BDUtils.AddSpBDTrigger(world, item, bdConfigs.GlobalSpecialBDModeID, bdConfigs.GlobalSpecialBDSeq);
		}
	}

	public static List<uint> CheckAllDropTableIdToItem(World world, uint ownerID)
	{
		List<uint> list = new List<uint>();
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
			.GetEntities();
		if (ownerID != 0)
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, ownerID);
			Entity[] array = entities;
			foreach (Entity entity in array)
			{
				if (teamGroupId == TeamUtils.GetTeamGroupId(world, entity.ID))
				{
					list.Add(entity.ID);
				}
			}
		}
		else
		{
			Entity[] array = entities;
			foreach (Entity entity2 in array)
			{
				list.Add(entity2.ID);
			}
		}
		return list;
	}

	private static void KeepPos(World world, Entity dropItem, List<int> paramA, List<int> paramB)
	{
	}

	private static void PickUpImmediately(World world, Entity dropItem, List<int> paramA, List<int> paramB)
	{
		DropItemDataComponent component = dropItem.GetComponent<DropItemDataComponent, Game>();
		if (component == null)
		{
			return;
		}
		Entity entity = world.GetEntity(component.OwnerEntityId);
		if (component.DropItemPickUp != null && entity != null && entity.HasTag(1001))
		{
			component.DropItemPickUp(world, dropItem, world.GetEntity(component.OwnerEntityId), component.TypeParamA, component.TypeParamB, component.TypeParamC, null);
			DropItemConfig dropItemConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDropItemConfig.Get(component.DropItemId);
			if (dropItemConfig != null && dropItemConfig.ExtraPickUpParam.Count != 0)
			{
				ExecuteExtraPickUpParam(world, entity, dropItemConfig.ExtraPickUpParam);
			}
			component.bIsNeedRemove = true;
		}
	}

	public static void ExecuteExtraPickUpParam(World world, Entity pickUpEntity, List<int> extraPickUpParam)
	{
		if (extraPickUpParam.Count == 0 || !LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		int num = extraPickUpParam[0];
		ETeam teamGroupId = (ETeam)TeamUtils.GetTeamGroupId(world, pickUpEntity.ID);
		switch (num)
		{
		case 1:
		{
			if (extraPickUpParam.Count < 3)
			{
				Log.Error($"[DropItemFuncLibrary] MonsterLineBuffAdd extraPickUpParam Count less 3 :{extraPickUpParam.Count}");
				break;
			}
			LevelModuleDataImpl_Ai moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI);
			if (moduleDataImpl == null)
			{
				break;
			}
			moduleDataImpl.AddMonsterLineBuff(world, teamGroupId, extraPickUpParam[1], extraPickUpParam[2], InGameGoodsType.SpBuff);
			if (GameModeUtils.IsARAMorARAMRankMode(world))
			{
				ARAMGameModeComponent singletonComponent2 = world.GetSingletonComponent<ARAMGameModeComponent>();
				switch (teamGroupId)
				{
				case ETeam.TeamPlayer1:
					singletonComponent2.LineBuffAddCount_1++;
					break;
				case ETeam.TeamPlayer2:
					singletonComponent2.LineBuffAddCount_2++;
					break;
				}
				world.GetSingletonEntity().ModifyComponent<GameStateComponent, Singleton>(1);
			}
			break;
		}
		case 2:
		{
			LevelModuleDataImpl_Ai moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI);
			if (moduleDataImpl == null)
			{
				break;
			}
			moduleDataImpl.SetTeamMonsterLineLevel(teamGroupId, extraPickUpParam[1], LevelModuleDataImpl_Ai.ELevelMonsterLineLevelTipEnum.Buff1);
			if (GameModeUtils.IsARAMorARAMRankMode(world))
			{
				ARAMGameModeComponent singletonComponent = world.GetSingletonComponent<ARAMGameModeComponent>();
				switch (teamGroupId)
				{
				case ETeam.TeamPlayer1:
					singletonComponent.LineLvUpCount_1++;
					break;
				case ETeam.TeamPlayer2:
					singletonComponent.LineLvUpCount_2++;
					break;
				}
				world.GetSingletonEntity().ModifyComponent<GameStateComponent, Singleton>(1);
			}
			break;
		}
		}
	}
}
