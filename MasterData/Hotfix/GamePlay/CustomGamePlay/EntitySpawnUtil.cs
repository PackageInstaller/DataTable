#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class EntitySpawnUtil
{
	public static Entity SpawnCameraEntity(World world)
	{
		BaseSceneEntitySpawnParameters baseSceneEntitySpawnParameters = world.AcquireEntitySpawnParameters<CameraEntityFactory, BaseSceneEntitySpawnParameters>(0u);
		baseSceneEntitySpawnParameters.SpawnPosition = float3.zero;
		return world.CreateEntity<Game>(EEntityUsage.ClientOnly, baseSceneEntitySpawnParameters);
	}

	public static Entity? SpawnLaserEntity(World world, float3 startPoint, float3 endPoint, uint casterID, uint ownerID, int laserID, bool bIsClientEntity = false)
	{
		return LaserUtils.SpawnLaser(world, startPoint, endPoint, casterID, ownerID, laserID, bIsClientEntity);
	}

	public static Entity? SpawnBulletEntity(World world, BulletFromParams bulletFromParams)
	{
		bulletFromParams.dynamicParam.InitialForwardVector = bulletFromParams.forwardVector;
		_ = bulletFromParams.dynamicParam.RankFactorThousand;
		return BulletUtil.SpawnBullet(world, bulletFromParams);
	}

	public static void SpawnAoeEntity(World world, AOEFromParams aoeFromParams, float delayTime = -1f)
	{
		AoeUtils.SpawnAoe(world, aoeFromParams, delayTime);
	}

	public static void SpawnMonsterEntity(World world, MonsterSpawnInfo spawnInfo)
	{
		MonsterUtility.SpawnMonster(world, spawnInfo);
	}

	public static void SpawnStandaloneMonsterEntity(World world, MonsterSpawnInfo spawnInfo)
	{
		spawnInfo.isStandaloneMonster = true;
		spawnInfo.StartActionImmediately = true;
		MonsterUtility.SpawnMonster(world, spawnInfo);
	}

	public static void SpawnSummonedEntity(World _world, SummonedSpawnInfo _spawnInfo)
	{
		SummonedUtility.SpawnSummoned(_world, _spawnInfo);
	}

	public static void SpawnSummonedEntity(World _world, float3 _spawnPosition, float3 _spawnEuler, float3 _forwardVector, uint _casterEntityId, uint _summonerEntityId, int _summonedInstanceId, bool _bindBullet, uint _netOwnerId = 0u)
	{
		SummonedUtility.SpawnSummoned(_world, _spawnPosition, _spawnEuler, _forwardVector, _casterEntityId, _summonerEntityId, _summonedInstanceId, _bindBullet, _netOwnerId);
	}

	public static bool SpawnRoleEntity(World world, RoleInfo roleInfo, uint playerEntityId, uint PlayerGroupId, uint playerId, float3 spawnPosition, float3 spawnRotation, float3 aimFloat3, bool isShow, out Entity roleEntity)
	{
		roleEntity = null;
		if (playerId == 0 || roleInfo.RoleId == 0)
		{
			return false;
		}
		CombatRoleSpawnParameters combatRoleSpawnParameters = world.AcquireEntitySpawnParameters<CombatRoleEntityFactory, CombatRoleSpawnParameters>(playerId);
		if (combatRoleSpawnParameters != null)
		{
			combatRoleSpawnParameters.Init();
			Log.Publish($"--------------------[CombatRoleSpawnParameters]: OnInitComponent_Authority playerEntityId :{playerEntityId} ->{combatRoleSpawnParameters?.ToString()} create new roleInfo Ref {combatRoleSpawnParameters?.roleData?.GetHashCode()}--------------------");
			combatRoleSpawnParameters.roleData.RoleSkinID = roleInfo.RoleSkinID;
			combatRoleSpawnParameters.roleData.AiId = roleInfo.AiId;
			combatRoleSpawnParameters.roleData.WeaponSkin = roleInfo.WeaponSkin;
			combatRoleSpawnParameters.roleData.WeaponSkinVariantIdList = roleInfo.WeaponSkinVariantIdList;
			combatRoleSpawnParameters.roleData.MeleeWeaponSkin = roleInfo.MeleeWeaponSkin;
			combatRoleSpawnParameters.roleData.MeleeWeaponSkinVariantIdList = roleInfo.MeleeWeaponSkinVariantIdList;
			AddBDIdList(world, playerEntityId, combatRoleSpawnParameters);
			combatRoleSpawnParameters.roleData.RoleId = roleInfo.RoleId;
			combatRoleSpawnParameters.roleData.Level = roleInfo.Level;
			combatRoleSpawnParameters.roleData.DecorationInfos.AddRange(roleInfo.DecorationInfos);
			combatRoleSpawnParameters.roleData.EmotesAnimList.AddRange(roleInfo.EmotesAnimList);
			combatRoleSpawnParameters.roleData.TrailingEffectId = roleInfo.TrailingEffectId;
			foreach (FRepPropertyInfo attr in roleInfo.Attrs)
			{
				combatRoleSpawnParameters.roleData.Attrs.Add(new FRepPropertyInfo(attr.PropertyEnum, attr.CurrentValue));
			}
			combatRoleSpawnParameters.PlayerEntityId = playerEntityId;
			combatRoleSpawnParameters.SpawnPosition = spawnPosition;
			combatRoleSpawnParameters.SpawnRotation = spawnRotation;
			combatRoleSpawnParameters.aimFloat3 = aimFloat3;
			combatRoleSpawnParameters.PlayerId = playerId;
			combatRoleSpawnParameters.PlayerGroupId = PlayerGroupId;
			roleEntity = world.CreateEntity<Game>(EEntityUsage.Replicated, combatRoleSpawnParameters);
			if (roleEntity != null)
			{
				roleEntity.GetComponent<RoleAvatarStateComponent, Game>().visualState = (isShow ? 1 : 0);
				RoleUtil.RecordRoleSpawn(roleEntity, spawnPosition, spawnRotation);
				if (isShow)
				{
					roleEntity.AddTag(46);
					if (!roleEntity.HasTag(36))
					{
						roleEntity.AddTag(36);
					}
					(roleEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor as CombatActorRole)?.InitAsAIPerceptionSource();
				}
			}
			return roleEntity != null;
		}
		return false;
	}

	public static bool SpawnBotEntity_Standalone(World world, RoleInfo roleInfo, float3 spawnPosition, float3 spawnRotation, uint PlayerGroupId, out Entity roleEntity)
	{
		roleEntity = null;
		if (roleInfo.RoleId == 0)
		{
			return false;
		}
		CombatRoleSpawnParameters combatRoleSpawnParameters = new CombatRoleSpawnParameters();
		combatRoleSpawnParameters.roleData.RoleSkinID = roleInfo.RoleSkinID;
		combatRoleSpawnParameters.roleData.AiId = roleInfo.AiId;
		if (combatRoleSpawnParameters.roleData.AiId == 0)
		{
			FillAiId(world, combatRoleSpawnParameters, roleInfo);
		}
		combatRoleSpawnParameters.roleData.WeaponSkin = roleInfo.WeaponSkin;
		combatRoleSpawnParameters.roleData.WeaponSkinVariantIdList = roleInfo.WeaponSkinVariantIdList;
		combatRoleSpawnParameters.roleData.MeleeWeaponSkin = roleInfo.MeleeWeaponSkin;
		combatRoleSpawnParameters.roleData.MeleeWeaponSkinVariantIdList = roleInfo.MeleeWeaponSkinVariantIdList;
		combatRoleSpawnParameters.roleData.RoleId = roleInfo.RoleId;
		combatRoleSpawnParameters.roleData.Level = roleInfo.Level;
		combatRoleSpawnParameters.roleData.DecorationInfos.AddRange(roleInfo.DecorationInfos);
		combatRoleSpawnParameters.roleData.EmotesAnimList.AddRange(roleInfo.EmotesAnimList);
		combatRoleSpawnParameters.roleData.TrailingEffectId = roleInfo.TrailingEffectId;
		foreach (FRepPropertyInfo attr in roleInfo.Attrs)
		{
			combatRoleSpawnParameters.roleData.Attrs.Add(new FRepPropertyInfo(attr.PropertyEnum, attr.CurrentValue));
		}
		combatRoleSpawnParameters.SpawnPosition = spawnPosition;
		combatRoleSpawnParameters.SpawnRotation = spawnRotation;
		combatRoleSpawnParameters.PlayerGroupId = PlayerGroupId;
		roleEntity = world.CreateEntity<Game>(EEntityUsage.Replicated, combatRoleSpawnParameters);
		return roleEntity != null;
	}

	private static void FillAiId(World world, CombatRoleSpawnParameters info, RoleInfo roleInfo)
	{
		foreach (AIRoleConfig data in world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAIRoleConfig.DataList)
		{
			if (data.RoleId == roleInfo.RoleId && data.Level >= 1)
			{
				info.roleData.AiId = data.Id;
				break;
			}
		}
	}

	public static bool SpawnTurretEntity(World world, TurretPointInfo pointInfo, out Entity entity)
	{
		TurretEntitySpawnParameters turretEntitySpawnParameters = world.AcquireEntitySpawnParameters<TurretEntityFactory, TurretEntitySpawnParameters>(0u);
		turretEntitySpawnParameters.SpawnPosition = pointInfo.Center.ToFloat3();
		turretEntitySpawnParameters.SpawnRotation = pointInfo.Rotation.ToFloat3();
		turretEntitySpawnParameters.GroupId = (uint)pointInfo.Team;
		turretEntitySpawnParameters.UniqueID = pointInfo.UniqueID;
		turretEntitySpawnParameters.Index = pointInfo.Index;
		turretEntitySpawnParameters.IsMainBase = pointInfo.IsMainBase;
		if (pointInfo.LinkIndexLst != null && pointInfo.LinkIndexLst.Count > 0)
		{
			turretEntitySpawnParameters.LinkIndexLst = new List<int>(pointInfo.LinkIndexLst.Count);
			turretEntitySpawnParameters.LinkIndexLst.AddRange(pointInfo.LinkIndexLst);
		}
		entity = world.CreateEntity<Game>(EEntityUsage.Replicated, turretEntitySpawnParameters);
		return entity != null;
	}

	public static bool SpawnMonsterEntity(World world, MonsterSpawnInfo monsterSpawnInfo, out Entity entity)
	{
		MonsterSpawnParameters monsterSpawnParameters = world.AcquireEntitySpawnParameters<MonsterEntityFactory, MonsterSpawnParameters>(0u);
		monsterSpawnParameters.SpawnPosition = monsterSpawnInfo.SpawnPos;
		monsterSpawnParameters.SpawnRotation = monsterSpawnInfo.SpawnRot;
		monsterSpawnParameters.SpawnInfo = monsterSpawnInfo;
		entity = world.CreateEntity<Game>(EEntityUsage.Replicated, monsterSpawnParameters);
		if (entity != null)
		{
			return true;
		}
		return false;
	}

	public static void AddBDIdList(World world, uint playerEntityId, CombatRoleSpawnParameters info)
	{
		_ = world.GetEntity(playerEntityId)?.GetComponent<PlayerRoleConfigComponent, Game>().RoleDatas;
	}

	public static void SpawnConfigPlayerRole(World world, uint playerId, string playerName, int roleConfigId)
	{
		PlayerRoleCreateConfig playerRoleCreateConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPlayerRoleCreateConfig.Get(roleConfigId);
		if (playerRoleCreateConfig != null)
		{
			NetworkedPlayerLifecycleBaseComponent singletonComponent = world.GetSingletonComponent<NetworkedPlayerLifecycleBaseComponent>();
			BattlePlayerSyncInfo battlePlayerSyncInfo = new BattlePlayerSyncInfo
			{
				PlayerId = playerId,
				GroupId = (uint)playerRoleCreateConfig.GroupId,
				GroupIndex = (uint)playerRoleCreateConfig.GroupIndex,
				PlayerName = playerName,
				StandaloneSpawnPos = 
				{
					x = playerRoleCreateConfig.SpawnPosition.X,
					y = playerRoleCreateConfig.SpawnPosition.Y,
					z = playerRoleCreateConfig.SpawnPosition.Z
				},
				StandaloneSpawnRot = 
				{
					x = playerRoleCreateConfig.SpawnRotation.X,
					y = playerRoleCreateConfig.SpawnRotation.Y,
					z = playerRoleCreateConfig.SpawnRotation.Z
				}
			};
			if (playerRoleCreateConfig.RoleId1 > 0)
			{
				RoleInfo item = new RoleInfo
				{
					RoleId = (uint)playerRoleCreateConfig.RoleId1
				};
				battlePlayerSyncInfo.RoleInfos.Add(item);
			}
			if (playerRoleCreateConfig.RoleId2 > 0)
			{
				RoleInfo item2 = new RoleInfo
				{
					RoleId = (uint)playerRoleCreateConfig.RoleId2
				};
				battlePlayerSyncInfo.RoleInfos.Add(item2);
			}
			if (playerRoleCreateConfig.RoleId3 > 0)
			{
				RoleInfo item3 = new RoleInfo
				{
					RoleId = (uint)playerRoleCreateConfig.RoleId3
				};
				battlePlayerSyncInfo.RoleInfos.Add(item3);
			}
			singletonComponent.SpawningStandalonePlayers.Enqueue(battlePlayerSyncInfo);
		}
	}

	public static void SpawnStandalonePlayerRole(World world, uint playerId, uint roleConfigId, uint groupId, uint groupIndex, float3 spawnPosition, float3 spawnRotation)
	{
		NetworkedPlayerLifecycleBaseComponent singletonComponent = world.GetSingletonComponent<NetworkedPlayerLifecycleBaseComponent>();
		if (singletonComponent != null)
		{
			BattlePlayerSyncInfo battlePlayerSyncInfo = new BattlePlayerSyncInfo
			{
				IsAIPlayer = true,
				PlayerId = playerId,
				GroupId = groupId,
				GroupIndex = groupIndex,
				StandaloneSpawnPos = spawnPosition,
				StandaloneSpawnRot = spawnRotation
			};
			RoleInfo item = new RoleInfo
			{
				RoleId = roleConfigId
			};
			battlePlayerSyncInfo.RoleInfos.Add(item);
			singletonComponent.SpawningStandalonePlayers.Enqueue(battlePlayerSyncInfo);
		}
	}
}
