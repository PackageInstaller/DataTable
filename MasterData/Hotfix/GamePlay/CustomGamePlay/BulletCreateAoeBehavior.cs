using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBenchMarkBehaviorType(EBulletBenchMarkBehaviorType.CreateAoe, 10)]
public class BulletCreateAoeBehavior : BulletBenchMarkBehaviorBase
{
	public int AoeTypeId;

	public float DelayTime;

	private bool useHitNormal;

	public bool isAreaDetailCheck;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		if (paramA.Count >= 1)
		{
			AoeTypeId = paramA[0];
			DelayTime = (float)paramB.GetByIndex(0) / 1000f;
			isAreaDetailCheck = paramC.GetByIndex(0) != 0;
			useHitNormal = paramC.GetByIndex(1) > 0;
		}
		else
		{
			bulletEntity.GetComponent<BulletDataComponent, Game>();
		}
	}

	protected override void OnReset()
	{
		AoeTypeId = 0;
		DelayTime = 0f;
		isAreaDetailCheck = false;
		useHitNormal = false;
	}

	public override void OnDoExecute(EBulletBehaviorType bulletBehaviorType)
	{
		if (bulletBehaviorType == EBulletBehaviorType.EBulletOnHit)
		{
			CreateAoeOnHit();
			return;
		}
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		if (component != null && component2 != null)
		{
			if (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone)
			{
				CreateAoe_Server(component, 0u, component.Position, (int)bulletBehaviorType, ref component2.Model);
			}
			else
			{
				CreateAoe_Client(component, 0u, component.Position, (int)bulletBehaviorType, ref component2.Model);
			}
		}
	}

	public void CreateAoeOnHit()
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		if (component != null && component2 != null)
		{
			float3 float5 = float3.zero;
			if (!component.hitResultList[0].HitNormal.Equals(float3.zero))
			{
				float5 = BDUtils.NormalizeSafe(component.hitResultList[0].HitNormal) * 0.05f;
			}
			float3 zero = float3.zero;
			zero = ((!(component.hitResultList[0].Distance <= 0.01f)) ? (component.hitResultList[0].HitLocation + float5) : (component.Position + float5));
			if (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone)
			{
				CreateAoe_Server(component, component.hitResultList[0].HitEntityId, (component.hitResultList.Count > 0) ? zero : float3.zero, 1, ref component2.Model);
			}
			else
			{
				CreateAoe_Client(component, component.hitResultList[0].HitEntityId, (component.hitResultList.Count > 0) ? zero : float3.zero, 1, ref component2.Model);
			}
		}
	}

	private void CreateAoe_Server(BulletDataComponent dataComp, uint referId, float3 spawnPosition, int hint, ref BulletModel bulletModel)
	{
		if (BulletUtil.IsBulletAutonomous(OwnerWorld, OwnerWorld.GetEntity(BulletEntityId)))
		{
			FAoeDynSpawnParameter dynParams = new FAoeDynSpawnParameter
			{
				RankFactorThousand = bulletModel.RankFactor.RankFactorThousand
			};
			quaternion spawnRotation = quaternion.identity;
			if (dataComp.hitResultList.Count > 0 && useHitNormal)
			{
				spawnRotation = Quaternion.FromToRotation(Vector3.up, dataComp.hitResultList[0].HitNormal.ToVector3()).ToQuaternion();
			}
			AOEFromParams aoeFromParams = new AOEFromParams
			{
				AOEId = AoeTypeId,
				OwnerId = dataComp.OwnerEntityId,
				CasterId = BulletEntityId,
				ReferId = referId,
				CreateType = (isAreaDetailCheck ? AOECreateType.AreaDetailCheck : AOECreateType.Normal),
				CreateFromType = AOECreateFromType.FromRequestNet_BulletBehaviorType,
				spawnPosition = spawnPosition,
				spawnRotation = spawnRotation,
				forwardVector = dataComp.ForwardVector,
				DebugIntParams1 = hint,
				DebugIntParams2 = hint,
				BDSource = bulletModel.BDSource,
				dynParams = dynParams
			};
			EntitySpawnUtil.SpawnAoeEntity(OwnerWorld, aoeFromParams);
		}
	}

	private void CreateAoe_Client(BulletDataComponent dataComp, uint referId, float3 spawnPosition, int hint, ref BulletModel bulletModel)
	{
		if (BulletUtil.IsBulletAutonomous(OwnerWorld, OwnerWorld.GetEntity(BulletEntityId)))
		{
			FAoeDynSpawnParameter dynParams = new FAoeDynSpawnParameter
			{
				RankFactorThousand = bulletModel.RankFactor.RankFactorThousand
			};
			quaternion spawnRotation = quaternion.identity;
			if (dataComp.hitResultList.Count > 0 && useHitNormal)
			{
				spawnRotation = Quaternion.FromToRotation(Vector3.up, dataComp.hitResultList[0].HitNormal.ToVector3()).ToQuaternion();
			}
			AOEFromParams fromParams = new AOEFromParams
			{
				AOEId = AoeTypeId,
				OwnerId = dataComp.OwnerEntityId,
				CasterId = BulletEntityId,
				ReferId = referId,
				CreateType = (isAreaDetailCheck ? AOECreateType.AreaDetailCheck : AOECreateType.Normal),
				CreateFromType = AOECreateFromType.FromRequestNet_BulletBehaviorType,
				spawnPosition = spawnPosition,
				spawnRotation = spawnRotation,
				forwardVector = dataComp.ForwardVector,
				DebugIntParams1 = hint,
				DebugIntParams2 = hint,
				BDSource = bulletModel.BDSource,
				dynParams = dynParams
			};
			AoeUtils.SpawnAoeWithOutAutoDetermine(OwnerWorld, fromParams, DelayTime);
			dataComp.bIsNeedTransportInfo = true;
		}
	}
}
