using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBenchMarkBehaviorType(EBulletBenchMarkBehaviorType.CreateObstacleItem, 10)]
public class BulletCreateObstacleItemBehavior : BulletBenchMarkBehaviorBase
{
	public int ObstacleItemId;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		ObstacleItemId = paramA.GetByIndex(0);
	}

	protected override void OnReset()
	{
		ObstacleItemId = 0;
	}

	public override void OnDoExecute(EBulletBehaviorType bulletBehaviorType)
	{
		if (bulletBehaviorType == EBulletBehaviorType.EBulletOnHit)
		{
			CreateOnHit();
			return;
		}
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		if (component != null && component2 != null)
		{
			CreateObstacleItem(component, component.Position, in component2.Model);
		}
	}

	public void CreateOnHit()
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
			CreateObstacleItem(component, zero, in component2.Model);
		}
	}

	private void CreateObstacleItem(BulletDataComponent dataComp, float3 pos, in BulletModel bulletModel)
	{
		float3 forward = BDUtils.NormalizeSafe(dataComp.ForwardVector);
		if (math.abs(forward.y) > 0.999f)
		{
			forward = OwnerWorld.GetEntity(BulletEntityId).GetComponent<BulletDynamicParamComponent, Game>().InitialForwardVector;
		}
		quaternion spawnRotation = quaternion.LookRotation(forward, float3.up);
		ObstacleItemParams obstacleItemParams = new ObstacleItemParams
		{
			ObstacleItemId = ObstacleItemId,
			CasterId = BulletEntityId,
			OwnerId = dataComp.OwnerEntityId,
			spawnPosition = pos,
			spawnRotation = spawnRotation,
			RankFactorThousand = bulletModel.RankFactor.RankFactorThousand
		};
		ObstacleItemUtils.SpawnObstacleItem(OwnerWorld, obstacleItemParams);
	}
}
