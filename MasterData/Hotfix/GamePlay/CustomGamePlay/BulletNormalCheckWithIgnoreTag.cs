using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletCheckHit, 2, 10)]
public class BulletNormalCheckWithIgnoreTag : BulletCheckHitBehaviorBase
{
	public bool IsCanAttackTeamMate;

	public List<int> TagsList;

	public int TagCheckType;

	public bool IsIgnoreEnvironment;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		IsCanAttackTeamMate = paramC.Count >= 1 && paramC[0] == 1;
		TagsList = paramB;
		TagCheckType = ((paramA.Count > 0) ? paramA[0] : 0);
		IsIgnoreEnvironment = paramA.Count > 1 && paramA[1] > 0;
	}

	protected override void OnReset()
	{
		IsCanAttackTeamMate = false;
		TagsList = null;
		TagCheckType = 0;
		IsIgnoreEnvironment = false;
	}

	public override bool DoCheck()
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent>();
		float3 float5 = new float3(component2.Model.Width.x * 0.5f, component2.Model.Width.y * 0.5f, component2.Model.Width.z * 0.5f);
		IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		float commandFrameTime = OwnerWorld.CommandFrameTime;
		int num = 0;
		if (component2.Model.EnvironmentCollisionScale < 0f)
		{
			num = service.BoxCastNonAlloc(OwnerWorld, component.LastPosition, float5, BDUtils.NormalizeSafe(component.Position - component.LastPosition), quaternion.identity, math.distance(component.LastPosition, component.Position), PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)component.OwnerTeamId), ref component.impactHelpInfo, 10, bIsIgnoreDetailCheck: true);
		}
		else
		{
			int num2 = service.BoxCastNonAlloc(OwnerWorld, component.LastPosition, float5 * component2.Model.EnvironmentCollisionScale, BDUtils.NormalizeSafe(component.Position - component.LastPosition), quaternion.identity, math.distance(component.LastPosition, component.Position), PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)component.OwnerTeamId, EBulletCheckLayerType.Environment), ref component.impactHelpInfo, 10, bIsIgnoreDetailCheck: true);
			List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
			int num3 = service.BoxCastNonAlloc(OwnerWorld, component.LastPosition, float5, BDUtils.NormalizeSafe(component.Position - component.LastPosition), quaternion.identity, math.distance(component.LastPosition, component.Position), PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)component.OwnerTeamId, EBulletCheckLayerType.Pawn), ref impactList, 10, bIsIgnoreDetailCheck: true);
			num = num2 + num3;
			MergeImpactListInPlace(ref component.impactHelpInfo, impactList);
			impactList.Clear();
			CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
		}
		for (int num4 = num - 1; num4 >= 0; num4--)
		{
			if ((uint)component.impactHelpInfo[num4].HitEntityId == 0)
			{
				if (IsIgnoreEnvironment)
				{
					component.impactHelpInfo.RemoveAt(num4);
				}
				continue;
			}
			if ((uint)component.impactHelpInfo[num4].HitEntityId == component.OwnerEntityId)
			{
				component.impactHelpInfo.RemoveAt(num4);
				continue;
			}
			bool flag = true;
			Entity entity2 = OwnerWorld.GetEntity(component.impactHelpInfo[num4].HitEntityId);
			if (entity2 != null && entity2.HasTag(1023))
			{
				if (component.impactHelpInfo[num4].ObstacleOcclusionType == EObstacleItemOcclusionType.BulletTransparent)
				{
					component.impactHelpInfo.RemoveAt(num4);
					continue;
				}
				IEntityActor entityActor = OwnerWorld.GetEntityActor<IEntityActor>(entity2);
				if (entityActor != null && entityActor is IBeHitTriggerAble beHitTriggerAble)
				{
					beHitTriggerAble.OnHit(OwnerWorld, component.impactHelpInfo[num4]);
				}
				flag = false;
			}
			if (!flag)
			{
				continue;
			}
			if (!IsCanAttackTeamMate && !TeamUtils.IsHostile(OwnerWorld, component.OwnerEntityId, component.impactHelpInfo[num4].HitEntityId))
			{
				component.impactHelpInfo.RemoveAt(num4);
				continue;
			}
			Entity entity3 = OwnerWorld.GetEntity(component.impactHelpInfo[num4].HitEntityId);
			if (entity3 != null && !entity3.CheckTags((EGamePlayTagMatchType)TagCheckType, TagsList))
			{
				component.impactHelpInfo.RemoveAt(num4);
			}
			else if (component.CheckIgnoreCollision(component.impactHelpInfo[num4].HitEntityId, commandFrameTime))
			{
				component.impactHelpInfo.RemoveAt(num4);
			}
		}
		component.hitResultList.Clear();
		component.hitResultList.AddRange(component.impactHelpInfo);
		return component.hitResultList.Count > 0;
	}
}
