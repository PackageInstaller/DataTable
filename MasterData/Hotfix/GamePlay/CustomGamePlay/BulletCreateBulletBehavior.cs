#define LOG_PUBLISH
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
[BulletBenchMarkBehaviorType(EBulletBenchMarkBehaviorType.CreateBullet, 10)]
public class BulletCreateBulletBehavior : BulletBenchMarkBehaviorBase
{
	public int BulletID;

	public int SplitNum = 1;

	private bool bIsOpenDivision;

	public float probability = 1f;

	public bool isTraceEntity;

	public float ReboundCheckAngle;

	public float ReboundCheckEnemyRange;

	public float DamageRatio = 1f;

	public bool UseLastBulletEndForwardVector;

	public bool UseLastBulletStartForwardVector;

	public bool SetVectorUp;

	public bool SetVectorforward;

	public float horizontalBias;

	public float verticalBias;

	public float angleBias;

	public float isRandomAngle;

	public int spawnPositionType;

	public bool IsRepeatTrack;

	public float BulletExtraSplitTimes;

	public float BulletExtraSplitTimesRaisePercent;

	public float BulletExtraSplitNumber;

	public float BulletExtraSplitNumberRaisePercent;

	public int BulletExtraSplitTimesHerit;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		if (paramA.Count >= 1)
		{
			BulletID = paramA[0];
		}
		if (paramA.Count >= 2)
		{
			SplitNum = paramA[1];
		}
		if (paramA.Count >= 3)
		{
			bIsOpenDivision = paramA[2] == 1;
		}
		if (paramA.Count >= 4)
		{
			probability = (float)paramA[3] / 1000f;
		}
		if (paramA.Count >= 5)
		{
			isTraceEntity = paramA[4] == 1;
		}
		if (paramA.Count >= 6)
		{
			ReboundCheckAngle = (float)paramA[5] / 1000f;
		}
		if (paramA.Count >= 7)
		{
			ReboundCheckEnemyRange = (float)paramA[6] / 1000f;
		}
		if (paramA.Count >= 8)
		{
			DamageRatio = (float)paramA[7] / 1000f;
		}
		if (paramB.Count >= 1)
		{
			UseLastBulletEndForwardVector = paramB[0] == 0;
			UseLastBulletStartForwardVector = paramB[0] == 1;
			SetVectorUp = paramB[0] == 2;
			SetVectorforward = paramB[0] == 3;
		}
		if (paramB.Count >= 2)
		{
			horizontalBias = (float)paramB[1] / 1000f;
		}
		if (paramB.Count >= 3)
		{
			verticalBias = (float)paramB[2] / 1000f;
		}
		if (paramB.Count >= 4)
		{
			angleBias = paramB[3];
		}
		if (paramB.Count >= 5)
		{
			isRandomAngle = paramB[4];
		}
		if (paramB.Count >= 6)
		{
			spawnPositionType = paramB[5];
		}
		uint ownerEntityId = bulletEntity.GetComponent<BulletDataComponent>().OwnerEntityId;
		ReboundCheckEnemyRange = (1f + GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraAutoAimDistanceRaisePercent)) * ReboundCheckEnemyRange + GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraAutoAimDistance);
		ReboundCheckEnemyRange = (1f + GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, ReboundCheckEnemyRange, EPropertyEnum.BulletExtraAutoAimDistanceRaisePercent)) * ReboundCheckEnemyRange + GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, ReboundCheckEnemyRange, EPropertyEnum.BulletExtraAutoAimDistance);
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
		BulletExtraSplitTimes = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraSplitTimes);
		BulletExtraSplitTimesRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraSplitTimesRaisePercent);
		BulletExtraSplitNumber = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraSplitNumber);
		BulletExtraSplitNumberRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraSplitNumberRaisePercent);
		BulletExtraSplitTimesHerit = (int)GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraSplitTimesHerit);
		bulletModel.maxSplitTimes = (int)AttributeCalculation((int)bulletModel.maxSplitTimes, BulletExtraSplitTimes, BulletExtraSplitTimesRaisePercent);
		SplitNum = (int)AttributeCalculation(SplitNum, BulletExtraSplitNumber, BulletExtraSplitNumberRaisePercent);
		BulletExtraSplitTimes = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraSplitTimes, EPropertyEnum.BulletExtraSplitTimes);
		BulletExtraSplitTimesRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraSplitTimesRaisePercent, EPropertyEnum.BulletExtraSplitTimesRaisePercent);
		BulletExtraSplitNumber = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraSplitNumber, EPropertyEnum.BulletExtraSplitNumber);
		BulletExtraSplitNumberRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraSplitNumberRaisePercent, EPropertyEnum.BulletExtraSplitNumberRaisePercent);
		BulletExtraSplitTimesHerit = (int)GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraSplitTimesHerit, EPropertyEnum.BulletExtraSplitTimesHerit);
		bulletModel.maxSplitTimes = (int)AttributeCalculation((int)bulletModel.maxSplitTimes, BulletExtraSplitTimes, BulletExtraSplitTimesRaisePercent);
		SplitNum = (int)AttributeCalculation(SplitNum, BulletExtraSplitNumber, BulletExtraSplitNumberRaisePercent);
	}

	protected override void OnReset()
	{
	}

	public override void OnDoExecute(EBulletBehaviorType bulletBehaviorType)
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		BulletDynamicParamComponent component3 = entity.GetComponent<BulletDynamicParamComponent, Game>();
		if (OwnerWorld.GetEntity(component.CasterEntityId) == null || !OwnerWorld.GetEntity(component.CasterEntityId).IsAutonomousEntity(OwnerWorld))
		{
			return;
		}
		int num = 1;
		if (component.DynParam.CurrentGeneration != 0)
		{
			num = component.DynParam.CurrentGeneration;
		}
		else
		{
			component.DynParam.CurrentGeneration = num;
		}
		if (num > (int)component2.Model.maxSplitTimes)
		{
			return;
		}
		num++;
		component.DynParam.CurrentGeneration = num;
		if (isTraceEntity)
		{
			TraceEntity(component, component2);
		}
		if (BulletID == -1)
		{
			BulletID = component.BulletId;
		}
		float3 float5 = component.Position;
		if (spawnPositionType == 0)
		{
			float5 = component.Position;
		}
		else if (spawnPositionType == 1)
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(OwnerWorld.GetEntity(component.OwnerEntityId), OwnerWorld);
			float5 = WeaponUtil.GetFireSocketPosition(OwnerWorld, component.OwnerEntityId, WeaponUtil.GetIsLeftWeaponFire(OwnerWorld, currentWeaponEntity));
		}
		float3 v = component.ForwardVector;
		if (UseLastBulletEndForwardVector)
		{
			v = component.ForwardVector;
		}
		else if (UseLastBulletStartForwardVector)
		{
			v = component3.InitialForwardVector;
		}
		else if (SetVectorUp)
		{
			v = float3.up;
			float5 += float3.up;
		}
		else if (SetVectorforward)
		{
			v = float3.forward;
		}
		v = BDUtils.NormalizeSafe(v);
		float num2 = angleBias;
		float num3 = ((SplitNum > 1) ? (-2f * angleBias / (float)(SplitNum - 1)) : 0f);
		for (int i = 0; i < SplitNum; i++)
		{
			Entity entity2 = null;
			float3 float6 = v;
			if (angleBias != 0f)
			{
				float6 = ((!(isRandomAngle > 0f)) ? math.mul(quaternion.AxisAngle(float3.up, math.radians(num2 + num3 * (float)i)), v) : MathExtendUtils.RandomUnitVectorInConeInDegrees(v, angleBias));
			}
			if (component.hitResultList.Count > 0)
			{
				BulletModelDataComponent component4 = entity.GetComponent<BulletModelDataComponent>();
				float5 += component.hitResultList[0].HitNormal * 2f * component4.Model.Width.x;
				if (UseLastBulletEndForwardVector)
				{
					float6 = math.reflect(float6, component.hitResultList[0].HitNormal);
				}
			}
			FBulletDynamicParam dynamicParam = new FBulletDynamicParam
			{
				BDSource = BDSource,
				RankFactorThousand = component2.Model.RankFactor.RankFactorThousand
			};
			if (math.isnan(float5.x) || math.isnan(float5.y) || math.isnan(float5.z))
			{
				string text = $"[BulletCreateBullet][exception] spawnPosition nan!!!! spawnPosition:{float5}, dataComp.Position:{component.Position}, dataComp.ForwardVector:{component.ForwardVector}";
				if (component.hitResultList.Count > 0)
				{
					text += $" hit_normal:{component.hitResultList[0].HitNormal} hit_pos:{component.hitResultList[0].HitLocation}";
				}
				Log.Error(text);
			}
			BulletFromParams bulletFromParams = new BulletFromParams
			{
				spawnPosition = float5,
				spawnRotation = float3.zero,
				forwardVector = float6,
				casterId = component.CasterEntityId,
				ownerId = component.OwnerEntityId,
				bulletId = BulletID,
				dynamicParam = dynamicParam,
				bIsClientEntity = true
			};
			entity2 = EntitySpawnUtil.SpawnBulletEntity(OwnerWorld, bulletFromParams);
			if (entity2 == null)
			{
				continue;
			}
			BulletDynamicParamComponent? bulletDynamicParamComponent = BulletUtil.GetBulletDynamicParamComponent(entity2);
			bulletDynamicParamComponent.EndPosition = component3.EndPosition;
			bulletDynamicParamComponent.TargetEntityId = component3.TargetEntityId;
			bulletDynamicParamComponent.ProjectilePitchAngle = component3.ProjectilePitchAngle;
			bulletDynamicParamComponent.ProjectileGravity = component3.ProjectileGravity;
			bulletDynamicParamComponent.ProjectileInitVelocity = component3.ProjectileInitVelocity;
			bulletDynamicParamComponent.InitialForwardVector = component3.InitialForwardVector;
			BulletModelDataComponent component5 = entity2.GetComponent<BulletModelDataComponent, Game>();
			if (component5 != null)
			{
				ref ObscuredFloat baseDamage = ref component5.Model.BaseDamage;
				baseDamage = (float)baseDamage * DamageRatio;
			}
			BulletDataComponent component6 = entity2.GetComponent<BulletDataComponent, Game>();
			if (component6 != null)
			{
				component6.DynParam.CurrentGeneration = num;
			}
			BulletModelDataComponent component7 = entity2.GetComponent<BulletModelDataComponent, Game>();
			for (int num4 = component7.bulletModelBehavior.OnBulletTweenBehaviorList.Count - 1; num4 >= 0; num4--)
			{
				if (component7.bulletModelBehavior.OnBulletTweenBehaviorList[num4] is BulletBezierTweenV2)
				{
					(component7.bulletModelBehavior.OnBulletTweenBehaviorList[num4] as BulletBezierTweenV2).InitBezierParamWithDirection(entity2);
				}
			}
		}
	}

	public void TraceEntity(BulletDataComponent dataComp, BulletModelDataComponent modelDataComp)
	{
		Entity entity = null;
		IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		int num = service.OverlapSphereNonAlloc(OwnerWorld, dataComp.Position, ReboundCheckEnemyRange, PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)dataComp.OwnerTeamId), ref impactList, 20);
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		for (int i = 0; i < num; i++)
		{
			if (OwnerWorld.GetEntity(impactList[i].HitEntityId.ID) != null && (!list.Contains(impactList[i].HitEntityId.ID) || IsRepeatTrack) && dataComp.hitResultList.Count > 0 && dataComp.hitResultList[0].HitEntityId.ID != impactList[i].HitEntityId.ID && PawnUtil.IsAlive(OwnerWorld.GetEntity(impactList[i].HitEntityId.ID)))
			{
				list.Add(impactList[i].HitEntityId.ID);
			}
		}
		float reboundCheckAngle = ReboundCheckAngle;
		float reboundCheckEnemyRange = ReboundCheckEnemyRange;
		for (int j = 0; j < impactList.Count; j++)
		{
			if (OwnerWorld.GetEntity(impactList[j].HitEntityId.ID) != null && dataComp.hitResultList.Count > 0 && impactList[j].HitEntityId.ID != dataComp.hitResultList[0].HitEntityId.ID && dataComp.hitResultList[0].HitEntityId.ID != dataComp.OwnerEntityId)
			{
				if (!(Vector3.Distance(impactList[j].HitObjPosition.ToVector3(), dataComp.hitResultList[0].HitObjPosition.ToVector3()) < reboundCheckEnemyRange))
				{
					CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
					return;
				}
				entity = OwnerWorld.GetEntity(impactList[j].HitEntityId.ID);
				if (!(Vector3.Angle(dataComp.ForwardVector.ToVector3(), dataComp.hitResultList[0].HitNormal.ToVector3()) < reboundCheckAngle))
				{
					CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
					return;
				}
				entity = OwnerWorld.GetEntity(impactList[j].HitEntityId.ID);
			}
		}
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
		float3 forwardVector = dataComp.ForwardVector;
		CombatActor combatActor = ((entity == null) ? null : entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor);
		if (entity != null && combatActor != null)
		{
			forwardVector = BDUtils.NormalizeSafe(combatActor.GetLogicPos() + float3.up - dataComp.Position);
		}
		dataComp.ForwardVector = forwardVector;
		CollectionPool<List<uint>, uint>.Release(list);
	}

	private Vector3 GenerateRandomVectorDegreeAngle(Vector3 baseVector, float angle)
	{
		baseVector = baseVector.normalized;
		Vector3 rhs = UnityEngine.Random.insideUnitSphere;
		if (Vector3.Cross(baseVector, rhs).sqrMagnitude < 0.001f)
		{
			rhs = Vector3.Cross(baseVector, Vector3.right);
		}
		Vector3 normalized = Vector3.Cross(baseVector, rhs).normalized;
		return Quaternion.AngleAxis(angle, normalized) * baseVector;
	}
}
