using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 13, 10)]
public class BulletTraceCurveTween : BulletTweenBehaviorBase
{
	private float maxDegreesPerSecond = 90f;

	private float LockingAngle = 90f;

	private float LockingRadius = 90f;

	private int targetFilterId;

	private int FollowTargetMode;

	private bool followBaseTarget;

	private float SearchTimeInMissing;

	private float DurationMissing;

	private bool refreshTargetOnFirstTween;

	private float DelayTime;

	protected override void OnInit(Entity bulletEntity)
	{
	}

	public override BulletDataComponent.BulletState GetExecuteState()
	{
		return (BulletDataComponent.BulletState)7;
	}

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		maxDegreesPerSecond = paramA.GetByIndex(0, 90);
		targetFilterId = paramA.GetByIndex(1);
		FollowTargetMode = paramA.GetByIndex(2);
		followBaseTarget = paramA.GetByIndex(3) > 0;
		SearchTimeInMissing = (float)paramA.GetByIndex(4) * 0.001f;
		DelayTime = (float)paramA.GetByIndex(5) * 0.001f;
		if (followBaseTarget)
		{
			refreshTargetOnFirstTween = true;
		}
		LockingAngle = paramB.GetByIndex(0, 90);
		LockingRadius = (float)paramB.GetByIndex(1, 90) * 0.001f;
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
		maxDegreesPerSecond = 90f;
		LockingAngle = 90f;
		LockingRadius = 90f;
		targetFilterId = 0;
		FollowTargetMode = 0;
		followBaseTarget = false;
		SearchTimeInMissing = 0f;
		DurationMissing = 0f;
		refreshTargetOnFirstTween = false;
		DelayTime = 0f;
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		if (DelayTime > 0f)
		{
			DelayTime -= OwnerWorld.CurrentFrameCommandFrameInterval;
			return float3.zero;
		}
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		BulletDynamicParamComponent component3 = entity.GetComponent<BulletDynamicParamComponent, Game>();
		if (component != null && component2 != null && component3 != null)
		{
			if (refreshTargetOnFirstTween)
			{
				refreshTargetOnFirstTween = false;
				component3.TargetEntityId = 0u;
			}
			Duration = AttributeCalculationByTick(Duration, BulletExtraTickDuration, BulletExtraTickDurationRaisePercent);
			if (Duration > MaxDuration)
			{
				Duration = MaxDuration;
			}
			component2.Model.MaxDuration = Duration;
			MoveSpeed = AttributeCalculationByTick(MoveSpeed, BulletExtraTickSpeed, BulletExtraTickSpeedRaisePercent);
			if (MoveSpeed > MaxMoveSpeed)
			{
				MoveSpeed = MaxMoveSpeed;
			}
			component2.Model.moveSpeed = MoveSpeed;
			DynamicChangeBulletModelAndEffectScale(entity);
			bool isMissing = false;
			float3 targetPos = CheckLockTargetMissingAndGetEndPos(component, component3.TargetEntityId, ref isMissing);
			if (isMissing)
			{
				component3.TargetEntityId = 0u;
			}
			SetBulletState(component, component3);
			switch (component.BulletCurState)
			{
			case BulletDataComponent.BulletState.Normal:
				return NormalBehavior(component, component3);
			case BulletDataComponent.BulletState.Lock:
				return LockBehavior(component, targetPos);
			case BulletDataComponent.BulletState.Missing:
				return MissingBehavior(component, component3);
			}
		}
		return float3.zero;
	}

	protected float3 CheckLockTargetMissingAndGetEndPos(BulletDataComponent dataComp, uint entityID, ref bool isMissing)
	{
		if (entityID == 0)
		{
			return float3.zero;
		}
		float3 float5 = float3.zero;
		Entity entity = OwnerWorld.GetEntity(entityID);
		CombatActor combatActor = ((entity == null) ? null : entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor);
		if (entity != null && combatActor != null && PawnUtil.IsAlive(entity) && entity.isEnabled)
		{
			float5 = combatActor.GetLogicPos() + float3.up;
			isMissing = false;
		}
		else
		{
			isMissing = true;
		}
		if (math.lengthsq(float5 - dataComp.Position) > math.lengthsq(LockingRadius))
		{
			float5 = float3.zero;
			isMissing = true;
		}
		if (math.clamp(math.AngleBetween(dataComp.ForwardVector, float5 - dataComp.Position), -9999.0, 180.0) > (double)LockingAngle)
		{
			float5 = float3.zero;
			isMissing = true;
		}
		return float5;
	}

	protected void SetBulletState(BulletDataComponent dataComp, BulletDynamicParamComponent dynamicParamComp)
	{
		if (dynamicParamComp.TargetEntityId != 0)
		{
			_ = dataComp.BulletCurState;
			_ = 2;
			dataComp.BulletCurState = BulletDataComponent.BulletState.Lock;
			return;
		}
		switch (dataComp.BulletCurState)
		{
		case BulletDataComponent.BulletState.Lock:
			DurationMissing = 0f;
			dataComp.BulletCurState = BulletDataComponent.BulletState.Missing;
			break;
		case BulletDataComponent.BulletState.Normal:
		case (BulletDataComponent.BulletState)3:
		case BulletDataComponent.BulletState.Missing:
			break;
		}
	}

	protected float3 NormalBehavior(BulletDataComponent dataComp, BulletDynamicParamComponent dynamicParamComp)
	{
		ApplyCheckTargetFilter(dataComp, dynamicParamComp);
		return float3.zero;
	}

	protected float3 LockBehavior(BulletDataComponent dataComp, float3 TargetPos)
	{
		float3 forwardVector = dataComp.ForwardVector;
		float3 float5 = BDUtils.NormalizeSafe(TargetPos - dataComp.Position);
		forwardVector = ((!(math.AngleBetween(dataComp.ForwardVector, float5) > (double)(OwnerWorld.CurrentFrameCommandFrameInterval * maxDegreesPerSecond))) ? float5 : math.rotate(quaternion.AxisAngle(BDUtils.NormalizeSafe(math.cross(dataComp.ForwardVector, float5)), math.radians(OwnerWorld.CurrentFrameCommandFrameInterval * maxDegreesPerSecond)), dataComp.ForwardVector));
		return forwardVector * MoveSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
	}

	protected float3 MissingBehavior(BulletDataComponent dataComp, BulletDynamicParamComponent dynamicParamComp)
	{
		if (DurationMissing < SearchTimeInMissing)
		{
			ApplyCheckTargetFilter(dataComp, dynamicParamComp);
		}
		DurationMissing += OwnerWorld.CurrentFrameCommandFrameInterval;
		return dataComp.ForwardVector * MoveSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
	}

	private uint ApplyCheckTargetFilter(BulletDataComponent dataComp, BulletDynamicParamComponent dynamicParamComp)
	{
		float3 position = dataComp.Position;
		float3 forwardVector = dataComp.ForwardVector;
		uint ownerEntityId = dataComp.OwnerEntityId;
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		int filterId = targetFilterId;
		TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, BulletEntityId, ownerEntityId, position, BDUtils.NormalizeSafe(forwardVector));
		targetFilterContext.CustomRadius(LockingRadius);
		uint result = 0u;
		TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, filterId, targetFilterContext, list);
		if (list.Count > 0)
		{
			switch (FollowTargetMode)
			{
			case 0:
			{
				bool isMissing = false;
				float num = float.PositiveInfinity;
				foreach (Entity item in list)
				{
					float3 float5 = CheckLockTargetMissingAndGetEndPos(dataComp, item.ID, ref isMissing);
					if (!isMissing)
					{
						float num2 = math.lengthsq(float5 - position);
						if (num2 < num)
						{
							num = num2;
							dynamicParamComp.TargetEntityId = item.ID;
						}
					}
				}
				break;
			}
			default:
				dynamicParamComp.TargetEntityId = list[0].ID;
				break;
			}
		}
		list?.Clear();
		CollectionPool<List<Entity>, Entity>.Release(list);
		return result;
	}
}
