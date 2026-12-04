using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using FluxEnum;
using UnityEngine;
using cfg.common;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.CreateCreatureInstantEvent, typeof(LogicTimelineCreateCreatureTrack), 10)]
public class TimelineCreateCreatureEvent : LogicTimelineInstantEventBase
{
	public AbilityCreateCreatureParam param;

	protected override void OnInit(World world, LogicTimelineInstantEventArgs instantArgs)
	{
		base.OnInit(world, instantArgs);
	}

	protected override LogicTimelineInstantEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineCreateCreatureEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineCreateCreatureEvent>();
		oneObject.param = param;
		return oneObject;
	}

	protected override void OnExecute(float curFrameIndex)
	{
		base.OnExecute(curFrameIndex);
		GameObject gameObject = null;
		if (!LogicTimelineHelper.TryGetOwnerTransForm(OwnerWorld, OwnerEntityID, out var ownerTF))
		{
			return;
		}
		LogicTimelineHelper.GetTransformInfo(param.SpawnPositionType, param.SpawnRotationType, param.TargetPositionType, ownerTF, OwnerWorld, OwnerEntityID, param.StartLocation, param.StartRotationEuler, param.TargetLocation, param.TargetRotationEuler, out var location, out var rotationEuler, out var optionalTargetPosition, out var optionalTargetEntityId, param.FirePointName, param.SpawnPointDistributionId, param.TargetPointDistributionId);
		float x = RandomUtil.worldRandomFloat(0f - param.AngleOffset, param.AngleOffset);
		float y = RandomUtil.worldRandomFloat(0f - param.AngleOffset, param.AngleOffset);
		Quaternion quaternion2 = Quaternion.Euler(x, y, 0f);
		Vector3 vector = Vector3.zero;
		if (param.UseProjectile && OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService).LaunchProjectile(out var velocity, location.ToFloat3(), optionalTargetPosition.ToFloat3(), param.ProjectilePitchAngle, param.ProjectileGravity))
		{
			vector = velocity.ToVector3();
		}
		if (vector == Vector3.zero)
		{
			if (param.OverridePitch != 0f)
			{
				rotationEuler = new Vector3(-1f * param.OverridePitch % 180f, rotationEuler.y, rotationEuler.z);
				vector = Quaternion.Euler(rotationEuler) * Vector3.forward;
			}
			else
			{
				vector = quaternion2 * Quaternion.Euler(rotationEuler) * Vector3.forward;
			}
		}
		switch (param.CreatureType)
		{
		case ECreatureType.Bullet:
		{
			FBulletDynamicParam dynamicParam = new FBulletDynamicParam
			{
				TargetEntityId = optionalTargetEntityId,
				EndPosition = optionalTargetPosition.ToFloat3(),
				ProjectileGravity = param.ProjectileGravity,
				ProjectilePitchAngle = param.ProjectilePitchAngle,
				ProjectileInitVelocity = vector.ToFloat3(),
				RankFactorThousand = 1000,
				BDSource = new BDSource
				{
					SourceType = EBDSourceType.Ability,
					BDSourceId = (uint)AbilityID
				}
			};
			BulletFromParams bulletFromParams = new BulletFromParams
			{
				spawnPosition = location.ToFloat3(),
				spawnRotation = Quaternion.identity.eulerAngles.ToFloat3(),
				forwardVector = vector.ToFloat3(),
				casterId = OwnerEntityID,
				ownerId = OwnerEntityID,
				bulletId = param.BulletTypeId,
				bIsClientEntity = true,
				dynamicParam = dynamicParam,
				isAiSpawnClientOnlyBullet = true
			};
			EntitySpawnUtil.SpawnBulletEntity(OwnerWorld, bulletFromParams);
			break;
		}
		case ECreatureType.AOE:
		case ECreatureType.AreaCheckDetail:
			if (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone)
			{
				FAoeDynSpawnParameter dynParams = new FAoeDynSpawnParameter
				{
					RankFactorThousand = 1000
				};
				AOEFromParams aoeFromParams = new AOEFromParams
				{
					AOEId = param.AOEId,
					OwnerId = OwnerEntityID,
					CasterId = OwnerEntityID,
					CreateType = ((param.CreatureType == ECreatureType.AreaCheckDetail) ? AOECreateType.AreaDetailCheck : AOECreateType.Normal),
					CreateFromType = AOECreateFromType.FromTimelineCreateCreatureEvent,
					spawnPosition = location.ToFloat3(),
					spawnRotation = Quaternion.Euler(rotationEuler).ToQuaternion(),
					forwardVector = vector.ToFloat3(),
					dynParams = dynParams,
					BDSource = new BDSource
					{
						SourceType = EBDSourceType.Ability,
						BDSourceId = (uint)AbilityID
					}
				};
				EntitySpawnUtil.SpawnAoeEntity(OwnerWorld, aoeFromParams);
			}
			break;
		case ECreatureType.Summoned:
			if (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone)
			{
				EntitySpawnUtil.SpawnSummonedEntity(OwnerWorld, location.ToFloat3(), rotationEuler.ToFloat3(), vector.ToFloat3(), OwnerEntityID, OwnerEntityID, param.SummonedInstanceId, _bindBullet: false);
			}
			break;
		case ECreatureType.RayCastBullet:
		{
			Bullet bullet = OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBullet.DataMap.get_Item(param.BulletTypeId);
			float distance = (float)bullet.MoveSpeed / 1000f * (float)bullet.MaxDuration / 1000f;
			float x2 = (float)bullet.Width.get_Item(0) / 1000f;
			float y2 = (float)bullet.Width.get_Item(1) / 1000f;
			float z = (float)bullet.Width.get_Item(2) / 1000f;
			float3 halfExtends = new float3(x2, y2, z) / 2f;
			List<ImpactInfo> hitResultList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
			RayCastBulletNormalCheck(location, halfExtends, vector, distance, ref hitResultList);
			RayCastBulletDoHit(hitResultList, bullet.PhysicsMaterialEffectID, bullet);
			CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(hitResultList);
			break;
		}
		}
		_ = gameObject == null;
	}

	private void RayCastBulletNormalCheck(Vector3 spawnLocation, float3 halfExtends, Vector3 spawnDirection, float distance, ref List<ImpactInfo> hitResultList)
	{
		IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		for (int num = service.BoxCastNonAlloc(OwnerWorld, spawnLocation.ToFloat3(), halfExtends, spawnDirection.ToFloat3(), quaternion.identity, distance, PhysicsLayerDefine.GetBulletCheckAllFlag(OwnerWorld, entity), ref hitResultList, 10, bIsIgnoreDetailCheck: true) - 1; num >= 0; num--)
		{
			if ((uint)hitResultList.get_Item(num).HitEntityId != 0)
			{
				if ((uint)hitResultList.get_Item(num).HitEntityId == OwnerEntityID)
				{
					hitResultList.RemoveAt(num);
				}
				else
				{
					Entity entity2 = OwnerWorld.GetEntity(hitResultList.get_Item(num).HitEntityId);
					if (entity2 != null && entity2.HasTag(36) && !TeamUtils.IsHostile(OwnerWorld, OwnerEntityID, hitResultList.get_Item(num).HitEntityId))
					{
						hitResultList.RemoveAt(num);
					}
				}
			}
		}
		hitResultList.Sort((ImpactInfo a, ImpactInfo b) => math.distance(a.HitLocation, a.StartPosition).CompareTo(math.distance(b.HitLocation, b.StartPosition)));
	}

	private void RayCastBulletDoHit(List<ImpactInfo> hitResultList, int PhysicsMaterialEffectID, Bullet bulletConfig)
	{
		if (hitResultList.Count == 0)
		{
			return;
		}
		ImpactInfo impactInfo = hitResultList.get_Item(0);
		Entity entity = OwnerWorld.GetEntity(impactInfo.HitEntityId);
		int materialId = (int)impactInfo.materialId;
		TbPhysicsMaterialEffectConfig tbPhysicsMaterialEffectConfig = OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPhysicsMaterialEffectConfig;
		if (tbPhysicsMaterialEffectConfig.DataMap.ContainsKey(PhysicsMaterialEffectID) && tbPhysicsMaterialEffectConfig.DataMap.get_Item(PhysicsMaterialEffectID).MaterialAudioIDMap.TryGetValue(materialId, out var value))
		{
			AudioUtil.GetAudioService(OwnerWorld).PostEvent(OwnerWorld, value, impactInfo.HitLocation);
		}
		Entity entity2 = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity2 != null && PawnUtil.ShouldPlayEffect(OwnerWorld, entity2))
		{
			SpawnBulletRayTrackEffect(impactInfo.StartPosition, impactInfo.RayDir, impactInfo.HitLocation);
		}
		if (!OwnerWorld.IsRunningDedicatedServer() && !OwnerWorld.IsStandalone)
		{
			return;
		}
		if (entity != null && entity.HasTag(36))
		{
			int teamGroupId = (int)TeamUtils.GetTeamGroupId(OwnerWorld, OwnerEntityID);
			RayCastBulletNormalOnHit(hitResultList.get_Item(0), bulletConfig, teamGroupId);
		}
		if (entity != null)
		{
			IEntityActor entityActor = OwnerWorld.GetEntityActor<IEntityActor>(entity);
			if (entityActor != null && entityActor is IBeHitTriggerAble beHitTriggerAble)
			{
				beHitTriggerAble.OnHit(OwnerWorld, impactInfo);
			}
		}
	}

	private void RayCastBulletNormalOnHit(ImpactInfo impactInfo, Bullet bulletConfig, int ownerTeamId)
	{
		Entity entity = OwnerWorld.GetEntity(impactInfo.HitEntityId);
		float damageNum = bulletConfig.BaseDamage;
		EDamageAttributeMarkers damageAttributeMark = EDamageAttributeMarkers.Normal;
		ApplyPointDamageInfo applyPointDamageInfo = ApplyPointDamageInfo.SpawnNew_ApplyPointDamageInfo(impactInfo, entity.ID, OwnerEntityID, damageNum, EDamageWay.EntityBullet, OwnerEntityID, -1, ownerTeamId, 0u, damageAttributeMark, EDamageType.Direct, bulletConfig.DamageTag, 0, impactInfo.HitObjPosition, bulletConfig.Id);
		applyPointDamageInfo.WeaponEntityId = OwnerEntityID;
		GamePlayStaticUtils.ApplyDamageTo(OwnerWorld, applyPointDamageInfo);
		PassiveSkillUtils.DoCommand(OwnerWorld, entity.ID, OwnerEntityID, CommandID.EOnBulletHit);
	}

	private void SpawnBulletRayTrackEffect(float3 startPos, float3 rotationEuler, float3 endPos)
	{
		VFXBallisticSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBallisticSpawnParam>();
		oneObject.VFXTypeId = 5u;
		oneObject.VFXIndexId = 45;
		oneObject.Position = startPos;
		oneObject.EndPosition = endPos;
		oneObject.Rotation = quaternion.Euler(rotationEuler);
		oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntityID);
		VFXUtils.SpawnAsyncVFX(OwnerWorld, oneObject);
	}

	public void PlayHitEffectAndDecal(ImpactInfo useResult, int hitMaterialEffectConfigID, Bullet bulletConfig)
	{
		int materialId = (int)useResult.materialId;
		TbPhysicsMaterialEffectConfig tbPhysicsMaterialEffectConfig = OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPhysicsMaterialEffectConfig;
		if (tbPhysicsMaterialEffectConfig.DataMap.ContainsKey(hitMaterialEffectConfigID) && tbPhysicsMaterialEffectConfig.DataMap.get_Item(hitMaterialEffectConfigID).MaterialEffectIDMap.TryGetValue(materialId, out var value))
		{
			if (OwnerWorld.IsRunningClient() && ImpactDecalUtil.CanSpawnHitEffect(OwnerWorld, useResult.HitLocation))
			{
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.VFXIndexId = value;
				oneObject.VFXTypeId = 3u;
				oneObject.ReceiverEntityId = useResult.HitEntityId;
				oneObject.SpawnerEntityId = OwnerEntityID;
				oneObject.Position = useResult.HitLocation;
				oneObject.Scale = new float3(1f, 1f, 1f);
				VFXUtils.SpawnAsyncVFX(OwnerWorld, oneObject);
			}
		}
		else
		{
			SpawnImpactDecal(useResult, bulletConfig);
		}
	}

	private void SpawnImpactDecal(ImpactInfo inImpactInfo, Bullet bulletConfig)
	{
		World ownerWorld = OwnerWorld;
		if (!ImpactDecalUtil.CanSpawnDecalEffect(ownerWorld, inImpactInfo.HitLocation))
		{
			return;
		}
		Entity entity = ownerWorld.GetEntity(inImpactInfo.HitEntityId);
		if ((entity != null && entity.HasTag(1009)) || inImpactInfo.HitPawnEntityId != 0)
		{
			return;
		}
		int decalEffectIndex = bulletConfig.DecalEffectIndex;
		if (decalEffectIndex != 0)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 1u;
			oneObject.VFXIndexId = decalEffectIndex;
			oneObject.Position = inImpactInfo.HitLocation;
			Entity entity2 = ownerWorld.GetEntity(inImpactInfo.HitEntityId);
			if (entity2 != null)
			{
				oneObject.ReceiverEntityId = entity2.ID;
			}
			oneObject.SpawnerEntityId = OwnerEntityID;
			float3 hitNormal = inImpactInfo.HitNormal;
			if ((double)math.abs(inImpactInfo.HitNormal.x) < 0.001 && (double)math.abs(inImpactInfo.HitNormal.z) < 0.001 && inImpactInfo.HitNormal.y != 0f)
			{
				hitNormal.x = 0.0001f;
			}
			quaternion rotation = quaternion.LookRotationSafe(hitNormal, float3.up);
			oneObject.Rotation = rotation;
			oneObject.Scale = RandomUtil.worldRandomFloat(0.8f, 1.01f);
			VFXUtils.SpawnAsyncVFX(ownerWorld, oneObject);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		param = default;
	}
}
