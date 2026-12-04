using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CSnapCheat;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 8, 10)]
public class BulletReboundTween : BulletTweenBehaviorBase
{
	public int TotalReboundTimes;

	public int ReboundTimes;

	public float ReboundCheckEnemyRange;

	public ObscuredFloat ReboundDamageChangePercent;

	public float ReboundCheckAngle;

	public bool IsRepeatTrack;

	public bool IsSoloRebound;

	public float SoloReboundRange = 1f;

	public bool LastHitIsEntity;

	public Entity LastHitEntity;

	public float LimitAngle;

	public float RandomPointRadius = 0.5f;

	public float BezierSpeed = 1.5f;

	private bool InitBezierTween;

	private float3 initPointItem;

	private float3 BezierPointInitItem;

	private float BezierInterpInitItem;

	private float3 StartPosInitItem;

	private bool NeedStopBezier;

	private uint targetId;

	private float3 targetPos;

	public float BulletExtraReboundDamage;

	public float BulletExtraReboundDamageRaisePercent;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		TotalReboundTimes = ((paramA.Count <= 0) ? 1 : paramA[0]);
		ReboundTimes = TotalReboundTimes;
		LimitAngle = ((paramA.Count > 3) ? ((float)paramA[3] / 1000f) : 180f);
		if (paramB.Count >= 2)
		{
			ReboundCheckEnemyRange = (float)paramB[0] / 1000f;
			ReboundDamageChangePercent = (float)paramB[1] / 1000f;
		}
		else
		{
			ReboundCheckEnemyRange = 0.5f;
			ReboundDamageChangePercent = 0.5f;
		}
		if (paramB.Count >= 3)
		{
			ReboundCheckAngle = (float)paramB[2] / 1000f;
		}
		else
		{
			ReboundCheckAngle = 360f;
		}
		if (paramA.Count >= 2 && paramA[1] == 1)
		{
			ReboundCheckEnemyRange = 0f;
		}
		if (paramA.Count >= 3 && paramA[2] == 1)
		{
			IsSoloRebound = true;
		}
		uint ownerEntityId = bulletEntity.GetComponent<BulletDataComponent>().OwnerEntityId;
		ReboundTimes = (int)((1f + GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraReboundTimesRaisePercent)) * (float)ReboundTimes) + (int)GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraReboundTimes);
		ReboundTimes = (int)GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, ReboundTimes, EPropertyEnum.BulletExtraReboundTimes);
		ReboundTimes = (int)((1f + GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, 0f, EPropertyEnum.BulletExtraReboundTimesRaisePercent)) * (float)ReboundTimes);
		ReboundCheckEnemyRange = (1f + GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraAutoAimDistanceRaisePercent)) * ReboundCheckEnemyRange + GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraAutoAimDistance);
		ReboundCheckEnemyRange = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, ReboundCheckEnemyRange, EPropertyEnum.BulletExtraAutoAimDistanceRaisePercent);
		if (GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraAutoAimRepeat) <= 1E-05f)
		{
			IsRepeatTrack = false;
		}
		else
		{
			IsRepeatTrack = true;
		}
		ReboundCheckAngle = (1f + GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraAutoAimAngleRaisePercent)) * ReboundCheckAngle + GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraAutoAimAngle);
		ReboundCheckAngle = (1f + GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, ReboundCheckAngle, EPropertyEnum.BulletExtraAutoAimAngleRaisePercent)) * ReboundCheckAngle + GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, ReboundCheckAngle, EPropertyEnum.BulletExtraAutoAimAngle);
		BulletExtraReboundDamage = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraReboundDamage);
		BulletExtraReboundDamage = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraReboundDamage, EPropertyEnum.BulletExtraReboundDamage);
		BulletExtraReboundDamageRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraReboundDamageRaisePercent);
		BulletExtraReboundDamageRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraReboundDamageRaisePercent, EPropertyEnum.BulletExtraReboundDamageRaisePercent);
	}

	protected override void OnReset()
	{
		TotalReboundTimes = 0;
		ReboundTimes = 0;
		ReboundCheckEnemyRange = 0f;
		ReboundDamageChangePercent = 0f;
		ReboundCheckAngle = 0f;
		IsRepeatTrack = false;
		LimitAngle = 0f;
		IsSoloRebound = false;
		SoloReboundRange = 1f;
		RandomPointRadius = 0.5f;
		BezierSpeed = 1.5f;
		LastHitIsEntity = false;
		LastHitEntity = null;
		InitBezierTween = false;
		NeedStopBezier = false;
		initPointItem = float3.zero;
		BezierPointInitItem = float3.zero;
		BezierInterpInitItem = 0f;
		StartPosInitItem = float3.zero;
		targetId = 0u;
		targetPos = float3.zero;
	}

	public override FBulletOnHitResult DoPreOnHit()
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		entity.GetComponent<BulletModelDataComponent, Game>();
		_ = ReboundCheckEnemyRange;
		_ = ReboundCheckAngle;
		_ = (float)ReboundDamageChangePercent;
		int reboundTimes = ReboundTimes;
		if (reboundTimes <= 0)
		{
			return new FBulletOnHitResult
			{
				bIsInterruptOnHit = false,
				bIsNeedDestroyThisHit = true
			};
		}
		Entity entity2 = null;
		IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		int num = service.OverlapSphereNonAlloc(OwnerWorld, component.hitResultList[0].HitLocation, ReboundCheckEnemyRange, PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)component.OwnerTeamId, EBulletCheckLayerType.Pawn), ref impactList, 99);
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		for (int i = 0; i < num; i++)
		{
			if (impactList[i].HitEntityId.ID != 0 && OwnerWorld.GetEntity(impactList[i].HitEntityId.ID) != null && (!list.Contains(impactList[i].HitEntityId.ID) || IsRepeatTrack) && component.hitResultList[0].HitEntityId.ID != impactList[i].HitEntityId.ID && PawnUtil.IsAlive(OwnerWorld.GetEntity(impactList[i].HitEntityId.ID)) && TeamUtils.IsHostile(OwnerWorld, component.OwnerEntityId, impactList[i].HitEntityId.ID))
			{
				list.Add(impactList[i].HitEntityId.ID);
			}
		}
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
		float num2 = ReboundCheckEnemyRange;
		ImpactInfo impactInfo = component.hitResultList[0];
		for (int j = 0; j < list.Count; j++)
		{
			uint num3 = list[j];
			if (CheckTargetReachAble(OwnerWorld, num3, impactInfo.HitLocation + impactInfo.HitNormal * 0.05f, component))
			{
				float3 logicPos = OwnerWorld.GetEntity(num3).GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
				float num4 = Vector3.Distance(logicPos.ToVector3(), component.hitResultList[0].HitLocation.ToVector3());
				float num5 = math.dot(BDUtils.NormalizeSafe(impactInfo.HitNormal), BDUtils.NormalizeSafe(logicPos - impactInfo.HitLocation));
				if (num4 < num2 && math.cos(math.radians(LimitAngle)) < num5)
				{
					entity2 = OwnerWorld.GetEntity(num3);
					num2 = num4;
				}
			}
		}
		if (!impactInfo.HitLocation.Equals(float3.zero))
		{
			component.Position = impactInfo.HitLocation + impactInfo.HitNormal * 0.1f;
		}
		float3 forwardVector;
		if (entity2 != null)
		{
			forwardVector = BDUtils.NormalizeSafe(entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos() + float3.up - component.Position);
			LastHitIsEntity = true;
			LastHitEntity = entity2;
		}
		else
		{
			forwardVector = math.reflect(component.ForwardVector, impactInfo.HitNormal);
			LastHitIsEntity = false;
		}
		component.ForwardVector = forwardVector;
		reboundTimes--;
		ReboundTimes = reboundTimes;
		CollectionPool<List<uint>, uint>.Release(list);
		return new FBulletOnHitResult
		{
			bIsInterruptOnHit = false,
			bIsNeedDestroyThisHit = false
		};
	}

	public override void DoAfterOnHit()
	{
		BulletModelDataComponent component = OwnerWorld.GetEntity(BulletEntityId).GetComponent<BulletModelDataComponent, Game>();
		DamageReduce(component, ReboundDamageChangePercent);
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		return float3.zero;
	}

	private void DamageReduce(BulletModelDataComponent modelDataComp, float reboundDamageChangePercent)
	{
		ref ObscuredFloat baseDamage = ref modelDataComp.Model.BaseDamage;
		baseDamage = (float)baseDamage * reboundDamageChangePercent;
		modelDataComp.Model.BaseDamage = AttributeCalculation(modelDataComp.Model.BaseDamage, BulletExtraReboundDamage, BulletExtraReboundDamageRaisePercent);
	}

	private bool CheckTargetReachAble(World world, uint targetEntityId, float3 startPosition, BulletDataComponent bulletData)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null || entity.GetComponent<BaseCombatActorComponent, Game>() == null)
		{
			return false;
		}
		float3 logicPos = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
		logicPos += new float3(0f, 0.2f, 0f);
		ImpactInfo impactInfo = new ImpactInfo();
		if (world.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheck(world, startPosition, logicPos, PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)bulletData.OwnerTeamId), ref impactInfo))
		{
			Debug.DrawLine(startPosition.ToVector3(), logicPos.ToVector3(), Color.magenta, 10f);
			if ((uint)impactInfo.HitEntityId != targetEntityId)
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
