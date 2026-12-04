using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 7, 10)]
public class BulletDapTween : BulletTweenBehaviorBase
{
	public float GravityAcceleration;

	public int ReboundTimes;

	public float ReboundCheckEnemyRange;

	public float VelocityAttenuation;

	public bool IsStatic;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		GravityAcceleration = (float)paramA[0] / 1000f;
		ReboundTimes = paramA[1];
		ReboundCheckEnemyRange = (float)paramA[2] / 1000f;
		VelocityAttenuation = 1f;
		if (paramB.Count >= 1)
		{
			VelocityAttenuation = (float)paramB[0] / 1000f;
		}
		IsStatic = false;
		if (paramB.Count >= 2)
		{
			IsStatic = paramB[1] == 1;
		}
		Duration = bulletModel.MaxDuration;
		MaxDuration = Duration;
		Duration = AttributeCalculation(Duration, BulletExtraDuration, BulletExtraDurationRaisePercent);
		MaxDuration = LimitingValueOfAttributeCalculation(Duration, BulletExtraDurationLimitation, BulletExtraDurationLimitationRaisePercent);
		MoveSpeed = bulletModel.moveSpeed;
		MaxMoveSpeed = MoveSpeed;
		MoveSpeed = AttributeCalculation(MoveSpeed, BulletExtraSpeed, BulletExtraSpeedRaisePercent);
		MaxMoveSpeed = LimitingValueOfAttributeCalculation(MoveSpeed, BulletExtraSpeedLimitation, BulletExtraSpeedLimitationRaisePercent);
	}

	protected override void OnReset()
	{
		GravityAcceleration = 0f;
		ReboundTimes = 0;
		ReboundCheckEnemyRange = 0f;
		VelocityAttenuation = 0f;
		IsStatic = false;
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		if (component != null && component2 != null)
		{
			_ = ReboundTimes;
			Vector3 down = Vector3.down;
			Vector3 vector = component.ForwardVector.ToVector3().normalized * component2.Model.moveSpeed;
			Vector3 vector2 = GravityAcceleration * down;
			Vector3 vector3 = vector + vector2;
			if (ReboundTimes == 0)
			{
				vector3 = Vector3.zero;
			}
			component2.Model.moveSpeed = vector3.magnitude;
			DynamicChangeBulletModelAndEffectScale(entity);
			return (vector3 * OwnerWorld.CurrentFrameCommandFrameInterval).ToFloat3();
		}
		return float3.zero;
	}

	public override FBulletOnHitResult DoPreOnHit()
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		if (component != null && component.hitResultList.Count < 1)
		{
			return default;
		}
		if (component != null && component2 != null)
		{
			Entity entity2 = OwnerWorld.GetEntity(component.hitResultList[0].HitEntityId);
			float commandFrameTime = OwnerWorld.CommandFrameTime;
			if ((double)component2.Model.RankedDamage > 0.001 && entity2 != null && entity2.HasTag(36) && component.CheckCanDamage(entity2.ID, commandFrameTime, 0f, EBulletIgnoreCheckType.Damage) && BulletUtil.IsBulletAutonomous(OwnerWorld, entity))
			{
				ImpactInfo impactInfo = component.hitResultList[0];
				BulletApplyDamage(entity, impactInfo, entity2.ID, component, component2, component2.Model.RankedDamage, isUpdateDamagedTime: true);
			}
			float reboundCheckEnemyRange = ReboundCheckEnemyRange;
			int reboundTimes = ReboundTimes;
			if (reboundTimes > 0 && component.hitResultList.Count > 0)
			{
				uint id = 0u;
				IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
				List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
				impactList.Clear();
				int num = 0;
				if (reboundCheckEnemyRange > 0.001f)
				{
					num = service.OverlapSphereNonAlloc(OwnerWorld, component.hitResultList[0].HitObjPosition, reboundCheckEnemyRange, PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)component.OwnerTeamId), ref impactList, 20, bIsIgnoreDetailCheck: true);
				}
				List<uint> list = CollectionPool<List<uint>, uint>.Get();
				for (int i = 0; i < component.hitResultList.Count; i++)
				{
					if (OwnerWorld.GetEntity(component.hitResultList[i].HitEntityId) != null && PawnUtil.IsAlive(OwnerWorld.GetEntity(component.hitResultList[i].HitEntityId)))
					{
						list.Add(component.hitResultList[i].HitEntityId);
					}
				}
				float num2 = 100000f;
				for (int j = 0; j < num; j++)
				{
					ImpactInfo impactInfo2 = impactList[j];
					if ((uint)impactInfo2.HitEntityId == 0 || list.Contains(impactInfo2.HitEntityId) || (uint)impactInfo2.HitEntityId == component.OwnerEntityId)
					{
						continue;
					}
					Entity entity3 = OwnerWorld.GetEntity(id);
					if (entity3 == null)
					{
						continue;
					}
					CombatActor baseCombatActor = entity3.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
					if (baseCombatActor != null)
					{
						continue;
					}
					float3 x = baseCombatActor.GetLogicPos() - component.Position;
					x.y = 0f;
					if (!(math.abs(x.x) < 0.01f) || !(math.abs(x.z) < 0.01f))
					{
						float num3 = math.length(x);
						if (num3 < num2)
						{
							id = impactInfo2.HitEntityId;
							num2 = num3;
						}
					}
				}
				CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
				ImpactInfo impactInfo3 = component.hitResultList[0];
				Entity entity4 = OwnerWorld.GetEntity(id);
				float3 forwardVector;
				if (entity4 != null && entity4.GetComponent<BaseCombatActorComponent>() != null)
				{
					CombatActor baseCombatActor2 = entity4.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
					float num4 = 0.75f;
					if (entity4.GetEntityActor<IEntityActor>() is IColliderDetail colliderDetail)
					{
						num4 = colliderDetail.GetHeight() / 2f;
					}
					forwardVector = BDUtils.NormalizeSafe(baseCombatActor2.GetLogicPos() + num4 * float3.up - impactInfo3.HitObjPosition);
				}
				else
				{
					forwardVector = Vector3.Reflect(component.ForwardVector.ToVector3(), impactInfo3.HitNormal.ToVector3()).normalized.ToFloat3();
				}
				if (math.abs(forwardVector.x) < 0.01f && math.abs(forwardVector.z) < 0.01f)
				{
					forwardVector = component.ForwardVector;
				}
				component.ForwardVector = forwardVector;
				reboundTimes--;
				ReboundTimes = reboundTimes;
				if (!impactInfo3.HitLocation.Equals(float3.zero))
				{
					component.Position = impactInfo3.HitLocation + impactInfo3.HitNormal * component2.Model.Width.x * 5f;
				}
				int reboundTimes2 = ReboundTimes;
				Vector3 down = Vector3.down;
				Vector3 vector = component.ForwardVector.ToVector3().normalized * component2.Model.moveSpeed;
				Vector3 vector2 = (float)(reboundTimes2 + 1) * GravityAcceleration * down * OwnerWorld.CurrentFrameCommandFrameInterval;
				Vector3 vector3 = (vector + vector2) * VelocityAttenuation;
				component2.Model.moveSpeed = vector3.magnitude;
				component.ForwardVector = vector3.normalized.ToFloat3();
				CollectionPool<List<uint>, uint>.Release(list);
			}
			if (ReboundTimes == 0)
			{
				if (IsStatic)
				{
					return new FBulletOnHitResult
					{
						bIsInterruptOnHit = false,
						bIsNeedDestroyThisHit = false
					};
				}
				return new FBulletOnHitResult
				{
					bIsInterruptOnHit = false,
					bIsNeedDestroyThisHit = true
				};
			}
		}
		return new FBulletOnHitResult
		{
			bIsInterruptOnHit = false,
			bIsNeedDestroyThisHit = false
		};
	}

	private Vector3 GetCenter(GameObject go)
	{
		return go.transform.position + new Vector3(0f, GetHeight(go) * 0.5f, 0f);
	}

	private float GetHeight(GameObject gameObject, bool tryUseViewProxy = false)
	{
		float num = -1f;
		if (gameObject == null)
		{
			return -1f;
		}
		Collider component = gameObject.GetComponent<Collider>();
		if (component != null)
		{
			num = component.bounds.size.y;
		}
		Mathf.Approximately(-1f, num);
		if (Mathf.Approximately(-1f, num))
		{
			return 0f;
		}
		return num;
	}
}
