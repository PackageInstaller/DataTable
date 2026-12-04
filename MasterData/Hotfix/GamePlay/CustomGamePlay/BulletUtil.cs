#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class BulletUtil
{
	public static Entity? SpawnBullet(World world, BulletFromParams bulletFromParams)
	{
		float3 spawnPosition = bulletFromParams.spawnPosition;
		float3 forwardVector = bulletFromParams.forwardVector;
		uint ownerId = bulletFromParams.ownerId;
		int bulletId = bulletFromParams.bulletId;
		bool isAiSpawnClientOnlyBullet = bulletFromParams.isAiSpawnClientOnlyBullet;
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBullet.DataMap.ContainsKey(bulletId))
		{
			Log.Error($"[Bullet]Config is Wrong,Excel Don't have Bullet ID:{bulletId}");
			return null;
		}
		if (BDUtils.CheckNan(spawnPosition) || BDUtils.CheckNan(forwardVector))
		{
			Log.Error($"[Bullet] spawn param found nan !!! Bullet ID:{bulletId}, spawnPosition:{spawnPosition}, forwardVector:{forwardVector}");
			return null;
		}
		Entity entity = world.GetEntity(ownerId);
		if (entity != null && entity.HasTag(35))
		{
			bulletFromParams.bIsClientEntity = false;
		}
		else if (isAiSpawnClientOnlyBullet)
		{
			return SpawnClientBulletForAI(world, bulletFromParams, 0u);
		}
		if (bulletFromParams.bIsClientEntity)
		{
			if (world.IsRunningClient())
			{
				return SpawnClientBullet_Client(world, bulletFromParams);
			}
			if (world.IsRunningDedicatedServer())
			{
				SpawnClientBullet_Server(world, bulletFromParams);
			}
		}
		else if (world.IsRunningClient())
		{
			SpawnServerBullet_Client(world, bulletFromParams);
		}
		else if (world.IsRunningDedicatedServer())
		{
			return SpawnServerBullet_Server(world, bulletFromParams);
		}
		return null;
	}

	public static Entity SpawnClientBulletForAI(World world, BulletFromParams bulletFromParams, uint netOwnerId)
	{
		if (netOwnerId == 0)
		{
			netOwnerId = world.GetSingletonComponent<NetOwnerIDComponent>().NetOwnerId;
		}
		if (netOwnerId == 0)
		{
			GamePlayStaticUtils.RefreshNetOwnerId(world);
			netOwnerId = world.GetSingletonComponent<NetOwnerIDComponent>().NetOwnerId;
		}
		if (world.IsRunningDedicatedServer())
		{
			return null;
		}
		BulletSpawnParameter bulletSpawnParameter = world.AcquireEntitySpawnParameters<BulletEntityFactory, BulletSpawnParameter>(0u);
		bulletSpawnParameter.paramStruct.CopyFrom(bulletFromParams, netOwnerId);
		return world.CreateEntity<Game>(EEntityUsage.ClientOnly, bulletSpawnParameter);
	}

	public static BulletDynamicParamComponent? GetBulletDynamicParamComponent(Entity entity)
	{
		if (entity == null)
		{
			return null;
		}
		BulletDynamicParamComponent component = entity.GetComponent<BulletDynamicParamComponent, Game>();
		if (component == null)
		{
			return null;
		}
		return component;
	}

	public static Entity? SpawnBulletOnReceiveNotify(World world, BulletFromParams bulletFromParams, uint netOwnerID)
	{
		BulletSpawnParameter bulletSpawnParameter = world.AcquireEntitySpawnParameters<BulletEntityFactory, BulletSpawnParameter>(0u);
		bulletSpawnParameter.paramStruct.CopyFrom(bulletFromParams, netOwnerID);
		return world.CreateEntity<Game>(EEntityUsage.ClientOnly, bulletSpawnParameter);
	}

	public static void AddBulletNotifyInfoToBattleKeyInfos(World world, Entity targetEntity, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		if (targetEntity != null)
		{
			BattleBulletCreateNetNotifyKeyMsg oneObject = CommonObjectPool.Instance().GetOneObject<BattleBulletCreateNetNotifyKeyMsg>();
			oneObject.BulletSpawnParameterStruct = bulletSpawnParameterStruct;
			BattleKeyInfoUtils.AddBattleKeyInfoNotify(world, oneObject);
		}
	}

	public static BulletBenchMarkBehaviorBase? SpawnNewBenchMarkBehavior(EBulletBenchMarkBehaviorType bulletBenchMarkBehaviorType)
	{
		if (BulletBehaviorLibrary.BulletBenchMarkBehaviorDic.TryGetValue(bulletBenchMarkBehaviorType, out BulletBenchMarkBehaviorBase value))
		{
			return CommonObjectPool.Instance().GetOneObject(value.GetType()) as BulletBenchMarkBehaviorBase;
		}
		return null;
	}

	private static Entity? SpawnClientBullet_Client(World world, BulletFromParams bulletFromParams)
	{
		BulletSpawnParameter bulletSpawnParameter = world.AcquireEntitySpawnParameters<BulletEntityFactory, BulletSpawnParameter>(0u);
		bulletSpawnParameter.paramStruct.CopyFrom(bulletFromParams, world.GetSingletonComponent<ReplicatedSessionComponent>().PlayerId);
		Entity result = world.CreateEntity<Game>(EEntityUsage.ClientOnly, bulletSpawnParameter);
		uint ownerId = bulletFromParams.ownerId;
		if (world.GetEntity(ownerId) == null)
		{
			return result;
		}
		if (!world.GetEntity(ownerId).IsAutonomousEntity(world))
		{
			return result;
		}
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendCreateBulletInfoReliable>.Index) is SendCreateBulletInfoReliable sendCreateBulletInfoReliable)
		{
			sendCreateBulletInfoReliable.bulletId = bulletFromParams.bulletId;
			sendCreateBulletInfoReliable.casterId = bulletFromParams.casterId;
			sendCreateBulletInfoReliable.ownerId = ownerId;
			sendCreateBulletInfoReliable.forwardVector = bulletFromParams.forwardVector;
			sendCreateBulletInfoReliable.spawnPosition = bulletFromParams.spawnPosition;
			sendCreateBulletInfoReliable.spawnRotation = bulletFromParams.spawnRotation;
			sendCreateBulletInfoReliable.netOwnerId = bulletSpawnParameter.paramStruct.NetOwnerId;
			sendCreateBulletInfoReliable.bIsClientEntity = true;
			sendCreateBulletInfoReliable.dynamicParam = bulletFromParams.dynamicParam;
			ReliableEventUtil.ClientSendReliableEvent(world, sendCreateBulletInfoReliable);
		}
		return result;
	}

	private static void SpawnClientBullet_Server(World world, BulletFromParams bulletFromParams)
	{
		if (world.GetSingletonComponent<AllConnectedPlayerIdComponent>().AllConnectedPlayerId != null && world.GetSingletonComponent<AllConnectedPlayerIdComponent>().AllConnectedPlayerId.Count > 0)
		{
			uint netOwnerId = world.GetSingletonComponent<NetOwnerIDComponent>().NetOwnerId;
			if (netOwnerId == 0)
			{
				GamePlayStaticUtils.RefreshNetOwnerId(world);
				netOwnerId = world.GetSingletonComponent<NetOwnerIDComponent>().NetOwnerId;
			}
			BulletSpawnParameterStruct bulletSpawnParameterStruct = default;
			bulletSpawnParameterStruct.CopyFrom(bulletFromParams, netOwnerId);
			AddBulletNotifyInfoToBattleKeyInfos(world, world.GetEntity(bulletFromParams.ownerId), ref bulletSpawnParameterStruct);
		}
	}

	private static void SpawnServerBullet_Client(World world, BulletFromParams bulletFromParams)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendCreateBulletInfoReliable>.Index) is SendCreateBulletInfoReliable sendCreateBulletInfoReliable)
		{
			sendCreateBulletInfoReliable.bulletId = bulletFromParams.bulletId;
			sendCreateBulletInfoReliable.casterId = bulletFromParams.casterId;
			sendCreateBulletInfoReliable.ownerId = bulletFromParams.ownerId;
			sendCreateBulletInfoReliable.forwardVector = bulletFromParams.forwardVector;
			sendCreateBulletInfoReliable.spawnPosition = bulletFromParams.spawnPosition;
			sendCreateBulletInfoReliable.spawnRotation = bulletFromParams.spawnRotation;
			sendCreateBulletInfoReliable.netOwnerId = 0u;
			sendCreateBulletInfoReliable.bIsClientEntity = false;
			sendCreateBulletInfoReliable.dynamicParam = bulletFromParams.dynamicParam;
			ReliableEventUtil.ClientSendReliableEvent(world, sendCreateBulletInfoReliable);
		}
	}

	private static Entity? SpawnServerBullet_Server(World world, BulletFromParams bulletFromParams)
	{
		BulletSpawnParameter bulletSpawnParameter = world.AcquireEntitySpawnParameters<BulletEntityFactory, BulletSpawnParameter>(0u);
		bulletSpawnParameter.paramStruct.CopyFrom(bulletFromParams, 0u);
		if (world.IsRunningDedicatedServer())
		{
			if (BulletDataAnalysis._BulletDataAnalysis == null)
			{
				BulletDataAnalysis._BulletDataAnalysis = new BulletDataAnalysis();
			}
			BulletDataAnalysis._BulletDataAnalysis.AddBulletAnalysis(world, bulletSpawnParameter);
		}
		return world.CreateEntity<Game>(EEntityUsage.Replicated, bulletSpawnParameter);
	}

	public static void PopulateBulletModel(Bullet bulletInfo, BDSource BDSource, int RankFactorThousand, ref BulletModel bulletModel)
	{
		bulletModel.moveSpeed = (float)bulletInfo.MoveSpeed / 1000f;
		bulletModel.bIsOpenMaxMoveDistanceCheck = bulletInfo.BIsOpenMaxMoveDistanceCheck;
		bulletModel.MaxMoveDistance = bulletInfo.MaxMoveDistance;
		bulletModel.BaseDamage = bulletInfo.BaseDamage;
		bulletModel.Width = new float3((float)bulletInfo.Width[0] * 0.001f, (float)bulletInfo.Width[1] * 0.001f, (float)bulletInfo.Width[2] * 0.001f);
		bulletModel.MaxDuration = (float)bulletInfo.MaxDuration * 0.001f;
		bulletModel.BulletEffectIndex = bulletInfo.BulletEffectIndex;
		bulletModel.MuzzleFlashEffectIndex = bulletInfo.MuzzleFlashEffectIndex;
		bulletModel.MuzzleFlashUseBulletPosition = bulletInfo.MuzzleFlashUseBulletPosition;
		bulletModel.MuzzleFlashUseFollow = bulletInfo.MuzzleFlashUseFollow;
		bulletModel.BulletTrailEffectIndex = bulletInfo.TrailingEffectIdex;
		bulletModel.HitEffectIndex = bulletInfo.HitEffectIndex;
		bulletModel.EffectForwardType = bulletInfo.EffectForwardType;
		bulletModel.DecalEffectIndex = bulletInfo.DecalEffectIndex;
		bulletModel.UseEffectTeamColor = bulletInfo.UseTeamColor == 1;
		bulletModel.HitMaterialEffectID = bulletInfo.PhysicsMaterialEffectID;
		bulletModel.maxSplitTimes = bulletInfo.MaxSplitTimes;
		bulletModel.SoundEffectFadein = bulletInfo.SoundEffectFadein;
		bulletModel.SoundEffectFadeout = bulletInfo.SoundEffectFadeout;
		bulletModel.SoundEffectHit = bulletInfo.SoundEffectHit;
		bulletModel.BDSource = BDSource;
		bulletModel.RankFactor = new RankFactor(RankFactorThousand);
		if (bulletInfo.EnvironmentCollisionScale == 0 || bulletInfo.EnvironmentCollisionScale == 1000)
		{
			bulletModel.EnvironmentCollisionScale = -1f;
		}
		else
		{
			bulletModel.EnvironmentCollisionScale = (float)bulletInfo.EnvironmentCollisionScale * 0.001f;
		}
		bulletModel.BulletEffectScale = new float3((float)bulletInfo.BulletEffectScale.GetByIndex(0, 1000) * 0.001f, (float)bulletInfo.BulletEffectScale.GetByIndex(1, 1000) * 0.001f, (float)bulletInfo.BulletEffectScale.GetByIndex(2, 1000) * 0.001f);
	}

	public static BulletAttribute PopulateBulletAttribute(Bullet bulletInfo)
	{
		if (GameConfigManager.TryAddBulletAttribute(bulletInfo, out BulletAttribute bulletAttribute))
		{
			return bulletAttribute;
		}
		Log.Error("[Bullet] not bulletAttribute. id:" + bulletInfo.Id);
		return null;
	}

	public static bool IsBulletAutonomous(World world, Entity bulletEntity)
	{
		if (bulletEntity == null)
		{
			return false;
		}
		if (world.IsStandalone)
		{
			return true;
		}
		BulletNetOwnerComponent component = bulletEntity.GetComponent<BulletNetOwnerComponent>();
		if (world.IsRunningDedicatedServer() && component.NetOwnerID == 0)
		{
			return true;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return false;
		}
		return component.NetOwnerID == entity.GetComponent<EntityReplicationDataComponent>().BelongedPlayerId;
	}
}
