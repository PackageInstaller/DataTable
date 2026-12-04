#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg;
using cfg.client;
using cfg.common;

namespace CustomGamePlay;

public static class BotUtility
{
	public const int MAX_ENEMY_QUEUE = 20;

	public const int MAX_THREATS = 16;

	public const int TotalBDSlot = 8;

	public const int MAX_BD_QUALITY = 5;

	public const int MIN_FRESH_COIN = 1000;

	public const int StartHostingTime = 20;

	public const int BuyItemTime = 60;

	public const int RotateSpeed = 540;

	public const int ADVANTAGE_FRAME = 3;

	public const float WAIT_TIME = 2f;

	public const float RETREAT_TIME = 3f;

	public const string TARGET_SUB_TREE = "TargetSubTree";

	public const string INVESTIGATE_SUB_TREE = "InvestigateSubTree";

	public const string FIRST_PRIORITY_TARGET_SUB_TREE = "FirstPriorityTargetSubTree";

	public const float MOVE_SPEED = 5.5f;

	public static List<float3> EightDirectionsForward = new List<float3>
	{
		new float3(0f, 0f, 1f),
		new float3(1f, 0f, 1f),
		new float3(-1f, 0f, 1f),
		new float3(1f, 0f, 0f),
		new float3(-1f, 0f, 0f),
		new float3(1f, 0f, -1f),
		new float3(-1f, 0f, -1f),
		new float3(0f, 0f, -1f)
	};

	public static bool IsOnOffMeshLink(World world, Entity ownerEntity, float3 prePosition, float3 nextPosition, int areaMask)
	{
		if (prePosition.y > nextPosition.y)
		{
			return false;
		}
		LevelModuleDataImpl_NavMesh moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_NavMesh>(world, EModuleCfgType.NavMeshData);
		if (moduleDataImpl == null || moduleDataImpl.NavMeshLinkConfig == null)
		{
			return false;
		}
		TransformPositionComponent component = ownerEntity.GetComponent<TransformPositionComponent, Game>();
		if (component == null)
		{
			return false;
		}
		_ = component.LogicPosition;
		float num = 0.16f;
		bool result = false;
		foreach (NavMeshLinkSingalConfig item in moduleDataImpl.NavMeshLinkConfig.m_NavMeshLinkConfig)
		{
			if (((1 << item.Area) & areaMask) == 0)
			{
				continue;
			}
			float3 float5 = float3.zero;
			float3 float6 = float3.zero;
			float3 worldStartPoint = item.GetWorldStartPoint();
			float3 worldEndPoint = item.GetWorldEndPoint();
			if (item.Bidirectional)
			{
				if (worldStartPoint.y <= worldEndPoint.y)
				{
					float5 = worldStartPoint;
					float6 = worldEndPoint;
				}
				else
				{
					float5 = worldEndPoint;
					float6 = worldStartPoint;
				}
			}
			else if (worldStartPoint.y <= worldEndPoint.y)
			{
				float5 = worldStartPoint;
				float6 = worldEndPoint;
			}
			if (math.lengthsq(float5 - float6) > 0f && math.lengthsq(prePosition - float5) <= num && math.lengthsq(nextPosition - float6) <= num)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool IsFullHp(World world, Entity ownerEntity)
	{
		if (world == null || ownerEntity == null)
		{
			return false;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.MaxHealth);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.Health);
		return finalPropertyValue == finalPropertyValue2;
	}

	public static AIActionType GetActionType(World world, Entity ownerEntity)
	{
		if (world == null || ownerEntity == null)
		{
			return AIActionType.Max;
		}
		return ownerEntity.GetComponent<BotPerceptionComponent, Game>()?.ActionType ?? AIActionType.Max;
	}

	public static bool GetIsAiPlayer(World world, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity != null)
		{
			EntityReplicationDataComponent component = entity.GetComponent<EntityReplicationDataComponent, Game>();
			if (component != null)
			{
				uint rootPlayerId = component.RootPlayerId;
				if (GetReliableMsgEntity(world, rootPlayerId, out Entity metaEntity))
				{
					return metaEntity.GetComponent<ReplicatedSessionComponent, Meta>().IsAIPlayer;
				}
			}
		}
		return false;
	}

	public static float GetHostTime(World world, uint rootPlayer)
	{
		AiAutoPlayMode aiAutoPlayMode = GetAiAutoPlayMode(world, rootPlayer);
		if (aiAutoPlayMode == null)
		{
			return 20f;
		}
		return (float)aiAutoPlayMode.Lowtime / 1000f;
	}

	public static float GetBuyItemTime(World world, uint rootPlayer)
	{
		AiAutoPlayMode aiAutoPlayMode = GetAiAutoPlayMode(world, rootPlayer);
		if (aiAutoPlayMode == null)
		{
			return 60f;
		}
		return (float)aiAutoPlayMode.Hightime / 1000f;
	}

	public static bool IsHostCompletelyWithRoleEntity(World world, Entity roleEntity)
	{
		EntityReplicationDataComponent component = roleEntity.GetComponent<EntityReplicationDataComponent, Game>();
		if (component == null || component.RootPlayerId == 0)
		{
			return false;
		}
		uint rootPlayerId = component.RootPlayerId;
		return IsHostCompletely(world, rootPlayerId);
	}

	public static bool IsHostCompletely(World world, uint rootPlayerId)
	{
		bool result = true;
		BotHostingComponent singletonComponent = world.GetSingletonComponent<BotHostingComponent>();
		if (singletonComponent != null && singletonComponent.disconnectedTime.TryGetValue(rootPlayerId, out var value))
		{
			return value > GetBuyItemTime(world, rootPlayerId);
		}
		return result;
	}

	public static bool IsHosted(World world, Entity entity)
	{
		BotHostingComponent singletonComponent = world.GetSingletonComponent<BotHostingComponent>();
		if (singletonComponent != null)
		{
			uint item = (entity?.GetComponent<EntityReplicationDataComponent, Game>())?.RootPlayerId ?? 0;
			return singletonComponent.hosted.Contains(item);
		}
		return false;
	}

	public static AiAutoPlayMode GetAiAutoPlayMode(World world, uint rootPlayer)
	{
		int num = 1;
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (GetRoleEntityByByRootPlayerId(world, rootPlayer, out Entity roleEntity))
		{
			RoleAvatarInfoComponent roleAvatarInfoComponent = roleEntity.Get<RoleAvatarInfoComponent, Game>();
			if (roleAvatarInfoComponent != null && roleAvatarInfoComponent.AiId > 0)
			{
				num = tables.TbAIRoleConfig.Get(roleAvatarInfoComponent.AiId)?.Level ?? num;
			}
		}
		return tables.TbAiAutoPlayMode.Get(num);
	}

	public static bool GetRoleEntityByByRootPlayerId(World world, uint rootPlayerId, out Entity? roleEntity)
	{
		IAllOfMatcher matcher = Matcher.AllOfTags(1001);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		foreach (Entity entity in entities)
		{
			RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component != null && component.PlayerId == rootPlayerId)
			{
				roleEntity = entity;
				return true;
			}
		}
		roleEntity = null;
		return false;
	}

	public static bool GetPlayerEntityByRootPlayerId(World world, uint rootPlayerId, out Entity? playerEntity)
	{
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(Matcher.AllOfTags(3).NoneOfTags(4));
		foreach (Entity entity in entities)
		{
			if (entity.GetComponent<PlayerIdComponent, Game>().PlayerId == rootPlayerId)
			{
				playerEntity = entity;
				return true;
			}
		}
		playerEntity = null;
		return false;
	}

	public static bool GetReliableMsgEntity(World world, uint rootPlayerId, out Entity metaEntity)
	{
		metaEntity = null;
		Entity[] entities = world.GetContexts().GetContext<Meta>().GetEntities(Matcher.AllOf(ComponentIndex<Meta, ReplicatedSessionComponent>.value));
		foreach (Entity entity in entities)
		{
			if (entity.GetComponent<ReplicatedSessionComponent, Meta>().PlayerId == rootPlayerId)
			{
				metaEntity = entity;
				return true;
			}
		}
		return false;
	}

	public static bool SearchForEnemyTurret(World world, Entity ownerEntity, out uint turretId, out float3 center, out float radius)
	{
		center = AIUtility.InvalidLocation;
		radius = -1f;
		turretId = 0u;
		INoneOfMatcher matcher = Matcher.AllOfTags(1018).NoneOfTags(17);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (!TeamUtils.IsHostile(world, ownerEntity, entity))
			{
				continue;
			}
			CombatActor combatActor = entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
			if (combatActor != null && combatActor is CombatActorMonster combatActorMonster && !combatActorMonster.IsPreviousTowerExists(world, entity))
			{
				int uniqueID = entity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
				Turret turretConfig = GameConfigManager.GetIConfigData<TurretTableInterface>(world).GetTurretConfig(uniqueID);
				if (turretConfig != null)
				{
					turretId = entity.ID;
					center = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
					radius = turretConfig.AttackRange;
					return true;
				}
			}
		}
		return false;
	}

	public static bool CheckAcrossCircle(List<float3> paths, float3 center, float radius)
	{
		bool flag = false;
		for (int i = 0; i < paths.Count; i++)
		{
			if (flag)
			{
				return true;
			}
			if (CheckDistance(paths[i], center, radius))
			{
				flag = true;
				return true;
			}
			if (i > 0)
			{
				flag |= MathExtendUtils.DoesPathCrossCircle(paths[i - 1].ToVector3(), paths[i].ToVector3(), center.ToVector3(), radius);
			}
		}
		return flag;
	}

	private static bool CheckDistance(float3 point, float3 center, float radius)
	{
		float3 x = point - center;
		if (math.abs(x.x) > radius)
		{
			return false;
		}
		if (math.abs(x.y) > radius)
		{
			return false;
		}
		if (math.abs(x.z) > radius)
		{
			return false;
		}
		if (math.sqrMagnitude(x) <= radius * radius)
		{
			return true;
		}
		return false;
	}

	public static bool SearchForTurret(World world, Entity ownerEntity, bool isHostile, out uint turretId, out float3 center, out float attackRadius)
	{
		center = AIUtility.InvalidLocation;
		attackRadius = -1f;
		turretId = 0u;
		INoneOfMatcher matcher = Matcher.AllOfTags(1018).NoneOfTags(17);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (TeamUtils.IsHostile(world, ownerEntity, entity) != isHostile)
			{
				continue;
			}
			CombatActor combatActor = entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
			if (combatActor != null && combatActor is CombatActorMonster combatActorMonster && !combatActorMonster.IsPreviousTowerExists(world, entity))
			{
				int uniqueID = entity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
				Turret turretConfig = GameConfigManager.GetIConfigData<TurretTableInterface>(world).GetTurretConfig(uniqueID);
				if (turretConfig != null)
				{
					turretId = entity.ID;
					center = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
					attackRadius = turretConfig.AttackRange;
					return true;
				}
			}
		}
		return false;
	}

	public static bool GetTurretID(World world, Entity ownerEntity, bool isHostile, out uint turretId)
	{
		turretId = 0u;
		INoneOfMatcher matcher = Matcher.AllOfTags(1018).NoneOfTags(17);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (TeamUtils.IsHostile(world, ownerEntity, entity) == isHostile)
			{
				CombatActor combatActor = entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
				if (combatActor != null && combatActor is CombatActorMonster combatActorMonster && !combatActorMonster.IsPreviousTowerExists(world, entity))
				{
					turretId = entity.ID;
					return true;
				}
			}
		}
		return false;
	}

	public static bool GetTurretID(World world, int team, out uint turretId)
	{
		turretId = 0u;
		INoneOfMatcher matcher = Matcher.AllOfTags(1018).NoneOfTags(17);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			CombatActor combatActor = PawnUtil.GetCombatActor(entity);
			if (combatActor != null)
			{
				uint teamGroupID = (combatActor as ITeamAgentGetter).GetTeamGroupID();
				if (team == teamGroupID && combatActor is CombatActorMonster combatActorMonster && !combatActorMonster.IsPreviousTowerExists(world, entity))
				{
					turretId = entity.ID;
					return true;
				}
			}
		}
		return false;
	}

	public static bool SearchForSpringArea(World world, Entity ownerEntity, out uint entityId, out float3 position)
	{
		IAnyOfMatcher matcher = Matcher.AnyOfTags(1009);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		foreach (Entity entity in entities)
		{
			InteractModelDataComponent component = entity.GetComponent<InteractModelDataComponent, Game>();
			if (component != null && component.InstanceXls.SubType == 3 && TeamUtils.IsTeamMate(ownerEntity, entity))
			{
				CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
				entityId = entity.ID;
				position = combatActor.GetLogicPos();
				return true;
			}
		}
		entityId = 0u;
		position = AIUtility.InvalidLocation;
		return false;
	}

	public static float GetHealthPercent(World world, Entity entity)
	{
		if (world == null || entity == null)
		{
			return 0f;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.MaxHealth);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.MaxArmor);
		float num = finalPropertyValue + finalPropertyValue2;
		if (num == 0f)
		{
			return 0f;
		}
		float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.Health);
		float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.Armor);
		return (finalPropertyValue3 + finalPropertyValue4) / num;
	}

	public static int GetWeaponType(World world, Entity entity)
	{
		int result = 0;
		uint curWeaponEntityID = WeaponOperationUtil.GetCurWeaponEntityID(entity);
		Entity entity2 = world.GetEntity(curWeaponEntityID);
		if (entity2 != null)
		{
			uint weaponId = WeaponUtil.GetWeaponId(entity2);
			if (weaponId != 0)
			{
				WeaponBase weaponBase = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbWeaponBase.Get((int)weaponId);
				if (weaponBase != null)
				{
					result = weaponBase.CareerName;
				}
			}
		}
		return result;
	}

	public static float GetCombatShootRange(World world, Entity entity)
	{
		if (world == null || entity == null)
		{
			return 0f;
		}
		float result = 0f;
		if (PawnUtil.IsRole(entity))
		{
			result = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.CombatShootRange) * 0.001f;
		}
		else if (PawnUtil.IsMonster(entity))
		{
			MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
			if (component != null)
			{
				result = (float)component.BaseProperty.CombatShootRange * 0.001f;
			}
		}
		return result;
	}

	public static float GetRotateSpeed(World world, Entity entity, float logicRotation, float targetRotation)
	{
		int num = 540;
		if (world == null || entity == null)
		{
			return num;
		}
		RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component == null || component.AiId <= 0)
		{
			return num;
		}
		AiAttr aIRoleAttrConfigWithAiID = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(world).GetAIRoleAttrConfigWithAiID(component.AiId);
		if (aIRoleAttrConfigWithAiID != null && aIRoleAttrConfigWithAiID.SteeringSpeed.Count > 0)
		{
			float num2 = math.abs(Mathf.DeltaAngle(logicRotation, targetRotation));
			foreach (KeyValuePair<int, int> item in aIRoleAttrConfigWithAiID.SteeringSpeed)
			{
				if ((float)item.Key >= num2)
				{
					num = item.Value;
					break;
				}
			}
		}
		return num;
	}

	public static bool SearchForOccupyTrigger(World world, out uint entityId, out float3 center, out quaternion quaternion, out float3 triggerRange)
	{
		center = AIUtility.InvalidLocation;
		quaternion = quaternion.identity;
		triggerRange = float3.zero;
		entityId = 0u;
		INoneOfMatcher matcher = Matcher.AllOfTags(54).NoneOfTags(17);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		int num = 0;
		if (num < entities.Length)
		{
			Entity entity = entities[num];
			entityId = entity.ID;
			CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
			center = combatActor.GetLogicPos();
			quaternion = combatActor.GetLogicRotation();
			BoundaryListenerComponent component = entity.GetComponent<BoundaryListenerComponent>();
			triggerRange = component.HalfExtents * 2f;
			return true;
		}
		return false;
	}

	public static bool GetOccupyBelongInfo(World world, out int occupyTeamId, out int competeTeamId)
	{
		occupyTeamId = 0;
		competeTeamId = 0;
		OccupyGameModeComponent singletonComponent = world.GetSingletonComponent<OccupyGameModeComponent>();
		if (singletonComponent == null)
		{
			return false;
		}
		occupyTeamId = singletonComponent.OwnedTeamGroupId;
		competeTeamId = singletonComponent.CompeteTeamGroupId;
		return true;
	}

	public static bool BotPurchaseGoods(World world, Entity playerEntity, uint rootPlayerId, int goodsIndex, int goodsId, int realId, int slotIndex = 0)
	{
		if (GetReliableMsgEntity(world, rootPlayerId, out Entity metaEntity))
		{
			GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
			GameStore gameStore = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameStore.Get(goodsId);
			int itemNum = BackPackUtils.GetItemNum(world, playerEntity, singletonComponent.CurrencyID);
			int itemPrice = gameStore.ItemPrice;
			ReplicatedSessionComponent component = metaEntity.GetComponent<ReplicatedSessionComponent, Meta>();
			ReliableMsgBaseComponent component2 = metaEntity.GetComponent<ReliableMsgBaseComponent, Meta>();
			if (ReliableMsgManager.Alloc(ReliableEventIndex<ReqStorePurchaseC2SReliableMsg>.Index) is ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg)
			{
				reqStorePurchaseC2SReliableMsg.playerId = playerEntity.ID;
				reqStorePurchaseC2SReliableMsg.goodsIndex = goodsIndex;
				reqStorePurchaseC2SReliableMsg.goodsId = goodsId;
				reqStorePurchaseC2SReliableMsg.realId = realId;
				reqStorePurchaseC2SReliableMsg.slotIndex = slotIndex;
				reqStorePurchaseC2SReliableMsg.purchaseType = ePurchaseType.AI;
				if (itemNum < itemPrice)
				{
					reqStorePurchaseC2SReliableMsg.purchaseType |= ePurchaseType.Preorder;
				}
				component.ReliableEventDispatcher.EnqueueEvent(reqStorePurchaseC2SReliableMsg, component2);
				Log.Publish($"[AI][SHOP][BotPurchaseGoods]entity = {playerEntity.ID}, purchaseType {reqStorePurchaseC2SReliableMsg.purchaseType} buy {reqStorePurchaseC2SReliableMsg.goodsId} ItemType:{gameStore.ItemType}, realId = {reqStorePurchaseC2SReliableMsg.realId}, index = {reqStorePurchaseC2SReliableMsg.goodsIndex} slotIndex；{slotIndex} currencyNum:{itemNum} price:{itemPrice}");
			}
			PlayerStoreComponent component3 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
			if (component3 != null)
			{
				component3.lastBoughtTime = world.CommandFrameTime;
			}
			return true;
		}
		return false;
	}

	public static bool BotPurchaseRefresh(World world, Entity playerEntity, uint rootPlayerId)
	{
		if (GetReliableMsgEntity(world, rootPlayerId, out Entity metaEntity))
		{
			PlayerStoreComponent component = playerEntity.GetComponent<PlayerStoreComponent, Game>();
			GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
			if (component.refresh_times <= 0)
			{
				if (singletonComponent.RefreshCost < 0)
				{
					return false;
				}
				if (BackPackUtils.GetItemNum(world, playerEntity, singletonComponent.CurrencyID) < singletonComponent.RefreshCost)
				{
					return false;
				}
			}
			ReplicatedSessionComponent component2 = metaEntity.GetComponent<ReplicatedSessionComponent, Meta>();
			ReliableMsgBaseComponent component3 = metaEntity.GetComponent<ReliableMsgBaseComponent, Meta>();
			if (ReliableMsgManager.Alloc(ReliableEventIndex<ReqStoreRefreshC2SReliableMsg>.Index) is ReqStoreRefreshC2SReliableMsg reqStoreRefreshC2SReliableMsg)
			{
				reqStoreRefreshC2SReliableMsg.playerId = playerEntity.ID;
				component2.ReliableEventDispatcher.EnqueueEvent(reqStoreRefreshC2SReliableMsg, component3);
			}
			return true;
		}
		return false;
	}

	public static void BotToggle(World world, bool enable)
	{
		Log.Publish($"[BotUtility] BotToggle = {enable}");
		IAllOfMatcher matcher = Matcher<Game>.AllOf<BotPerceptionComponent>();
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		IMatcher allBotMatcher = CommonMatcher.AllBotMatcher;
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			if (allBotMatcher.Matches(entity))
			{
				IEntityActor entityActor = entity.GetEntityActor<IEntityActor>();
				IBrain brain = entityActor as IBrain;
				if (enable)
				{
					brain?.StartAction();
					continue;
				}
				brain?.Stop();
				(entityActor as IAICommand)?.ClearNavMeshPath();
				CeaseFire(world, entity);
			}
		}
	}

	private static void CeaseFire(World world, Entity botEntity)
	{
		uint id = botEntity.GetComponent<RoleAvatarInfoComponent, Game>()?.PlayerEntityId ?? 0;
		Entity entity = world.GetEntity(id);
		if (entity == null)
		{
			return;
		}
		PlayerInputComponent component = entity.GetComponent<PlayerInputComponent, Game>();
		component.IsReAmmo = false;
		component.IsFiringList.Clear();
		component.IsStartFireList.Clear();
		component.IsStartFireList.Add(item: false);
		component.IsFiringList.Add(item: false);
		component.IsStopFireList.Add(item: true);
		uint curWeaponEntityID = WeaponOperationUtil.GetCurWeaponEntityID(botEntity);
		Entity entity2 = world.GetEntity(curWeaponEntityID);
		if (entity2 != null)
		{
			WeaponFireStateComponent component2 = entity2.GetComponent<WeaponFireStateComponent, Game>();
			if (component2 != null)
			{
				component2.m_WillStopFire = true;
				component2.m_PreFireFlag = false;
			}
		}
	}

	public static void SendAIEvent(Entity botEntity, EAIEvent _event, Entity sourceEntity)
	{
		Log.Publish($"[rose][SendAIEvent] to {botEntity.ID} {_event}");
		((botEntity.GetEntityActor<IEntityActor>() as IBrainGetter)?.GetIBrain())?.SendEvent(AIEventUtils.GetEventString(_event), (int)sourceEntity.ID, null);
	}
}
