using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 14, 10)]
public class BulletPierceTween : BulletTweenBehaviorBase
{
	private float thickness;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		thickness = ((paramA.Count > 0) ? ((float)paramA[0] * 0.001f) : 0f);
	}

	protected override void OnReset()
	{
		thickness = 0f;
	}

	public override FBulletOnHitResult DoPreOnHit()
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent>();
		ImpactInfo target = component.hitResultList[0];
		if (target.Distance <= 0.01f)
		{
			return new FBulletOnHitResult
			{
				bIsInterruptOnHit = false,
				bIsNeedDestroyThisHit = true
			};
		}
		uint num = target.HitEntityId;
		float3 hitLocation = target.HitLocation;
		float3 float5 = BDUtils.NormalizeSafe(component.Position - component.LastPosition) * -1f;
		float3 startPos = float5 * thickness * -1f + hitLocation;
		float3 halfExtents = new float3(component2.Model.Width.x * 0.5f, component2.Model.Width.y * 0.5f, component2.Model.Width.z * 0.5f);
		IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		int num2 = service.BoxCastNonAlloc(OwnerWorld, startPos, halfExtents, float5, quaternion.identity, thickness, PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)component.OwnerTeamId), ref impactList, 10, bIsIgnoreDetailCheck: true);
		for (int i = 0; i < num2; i++)
		{
			ImpactInfo source = impactList[i];
			if (!(source.Distance <= 0.01f) && (uint)source.HitEntityId == num)
			{
				component.Position = source.HitLocation;
				ImpactInfo.Copy(source, ref target);
				break;
			}
		}
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
		target.bAlreadyPenetrated = true;
		return new FBulletOnHitResult
		{
			bIsInterruptOnHit = false,
			bIsNeedDestroyThisHit = true
		};
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		return float3.zero;
	}
}
