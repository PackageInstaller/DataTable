using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 3, 10)]
public class BulletBezierTweenV2 : BulletTweenBehaviorBase
{
	public float3 StartPoint;

	public float3 ControlPoint;

	public float3 EndPoint;

	public float ControlPointOffsetXRangeMax;

	public float ControlPointOffsetXRangeMin;

	public float ControlPointOffsetYUpRangeMax;

	public float ControlPointOffsetYUpRangeMin;

	public float ControlPointOffsetYDownRangeMax;

	public float ControlPointOffsetYDownRangeMin;

	public float MaxChosePointDistance;

	public float MaxEndPointDistance;

	public float ControlPointChoseRangeMax;

	public float ControlPointCHoseRangeMin;

	public float CurveT;

	public float TotalLength;

	private float distanceMoved;

	private const int SAMPLE_COUNT = 100;

	private float[] lookupTable = new float[101];

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		MoveSpeed = bulletModel.moveSpeed;
		ControlPointChoseRangeMax = ((paramA.Count > 0) ? ((float)paramA[0] / 1000f) : 0.7f);
		ControlPointCHoseRangeMin = ((paramA.Count > 1) ? ((float)paramA[1] / 1000f) : 0.3f);
		ControlPointOffsetXRangeMax = ((paramA.Count > 2) ? ((float)paramA[2] / 1000f) : 50f);
		ControlPointOffsetXRangeMin = ((paramA.Count > 3) ? ((float)paramA[3] / 1000f) : 3f);
		ControlPointOffsetYUpRangeMax = ((paramA.Count > 4) ? ((float)paramA[4] / 1000f) : 50f);
		ControlPointOffsetYUpRangeMin = ((paramA.Count > 5) ? ((float)paramA[5] / 1000f) : 3f);
		ControlPointOffsetYDownRangeMax = ((paramA.Count > 6) ? ((float)paramA[6] / 1000f) : 5f);
		ControlPointOffsetYDownRangeMin = ((paramA.Count > 7) ? ((float)paramA[7] / 1000f) : 1f);
		MaxChosePointDistance = ((paramA.Count > 8) ? ((float)paramA[8] / 1000f) : 10f);
		MaxEndPointDistance = ((paramA.Count > 9) ? ((float)paramA[9] / 1000f) : 50f);
		InitBezierParam(bulletEntity);
	}

	private void InitBezierParam(Entity bulletEntity)
	{
		BulletDataComponent component = bulletEntity.GetComponent<BulletDataComponent, Game>();
		StartPoint = component.Position;
		EndPoint = bulletEntity.GetComponent<BulletDynamicParamComponent, Game>().EndPosition;
		if (EndPoint.Equals(float3.zero))
		{
			EndPoint = component.Position + component.ForwardVector * 50f;
		}
		ControlPoint = GenerateRandomControlPointPosition(bulletEntity);
		CurveT = 0f;
		TotalLength = 0f;
		TotalLength = EstimateBezierCurveLength(100);
		distanceMoved = 0f;
	}

	public void InitBezierParamWithDirection(Entity bulletEntity)
	{
		BulletDataComponent component = bulletEntity.GetComponent<BulletDataComponent, Game>();
		StartPoint = component.Position;
		EndPoint = component.Position + component.ForwardVector * MaxEndPointDistance;
		ControlPoint = GenerateRandomControlPointPosition(bulletEntity);
		CurveT = 0f;
		TotalLength = 0f;
		TotalLength = EstimateBezierCurveLength(100);
		distanceMoved = 0f;
	}

	protected override void OnInit(Entity bulletEntity)
	{
	}

	public override FBulletOnHitResult DoPreOnHit()
	{
		CurveT = 1.1f;
		return new FBulletOnHitResult
		{
			bIsInterruptOnHit = false,
			bIsNeedDestroyThisHit = true
		};
	}

	protected override void OnReset()
	{
		StartPoint = float3.zero;
		ControlPoint = float3.zero;
		EndPoint = float3.zero;
		ControlPointOffsetXRangeMax = 0f;
		ControlPointOffsetXRangeMin = 0f;
		ControlPointOffsetYUpRangeMax = 0f;
		ControlPointOffsetYUpRangeMin = 0f;
		ControlPointOffsetYDownRangeMax = 0f;
		ControlPointOffsetYDownRangeMin = 0f;
		MaxChosePointDistance = 0f;
		MaxEndPointDistance = 0f;
		ControlPointChoseRangeMax = 0f;
		ControlPointCHoseRangeMin = 0f;
		CurveT = 0f;
		TotalLength = 0f;
		distanceMoved = 0f;
		Array.Clear(lookupTable, 0, lookupTable.Length);
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		BulletDataComponent component = OwnerWorld.GetEntity(BulletEntityId).GetComponent<BulletDataComponent, Game>();
		if (CurveT < 1f)
		{
			float num = distanceMoved;
			distanceMoved += MoveSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
			float distance = math.min(distanceMoved, TotalLength);
			CurveT = GetCurveTByDistance(distance, num);
			float3 float5 = CalculateQuadraticBezierPoint(CurveT, StartPoint, ControlPoint, EndPoint);
			if (CurveT > 1f)
			{
				float5 = EndPoint;
			}
			return float5 - component.Position;
		}
		return component.ForwardVector * MoveSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
	}

	private float3 CalculateQuadraticBezierPoint(float t, float3 p0, float3 p1, float3 p2)
	{
		float num = 1f - t;
		float num2 = t * t;
		return num * num * p0 + 2f * num * t * p1 + num2 * p2;
	}

	private float EstimateBezierCurveLength(int sampleCount)
	{
		float num = 0f;
		float3 x = StartPoint;
		lookupTable[0] = 0f;
		for (int i = 1; i <= sampleCount; i++)
		{
			float t = (float)i / (float)sampleCount;
			float3 float5 = CalculateQuadraticBezierPoint(t, StartPoint, ControlPoint, EndPoint);
			num += math.distance(x, float5);
			x = float5;
			lookupTable[i] = num;
		}
		return num;
	}

	private float GetCurveTByDistance(float distance, float distanceMoved)
	{
		if (distance <= 0f)
		{
			return 0f;
		}
		if (distance >= TotalLength)
		{
			return 1f;
		}
		for (int i = math.clamp((int)(distanceMoved / TotalLength * 100f), 0, 99); i < 100; i++)
		{
			if (lookupTable[i] < distance && lookupTable[i + 1] >= distance)
			{
				float s = InverseLerp(lookupTable[i], lookupTable[i + 1], distance);
				return math.lerp((float)i * 1f, (float)i + 1f, s) / 100f;
			}
		}
		return 1f;
	}

	private static float InverseLerp(float a, float b, float value)
	{
		if (math.abs(b - a) < 1E-06f)
		{
			return 0.5f;
		}
		return (value - a) / (b - a);
	}

	private float3 GenerateRandomControlPointPosition(Entity bulletEntity)
	{
		float3 float5 = BDUtils.NormalizeSafe(EndPoint - StartPoint);
		float x = math.distance(StartPoint, EndPoint);
		x = math.clamp(x, 0f, MaxChosePointDistance);
		float num = RandomUtil.worldRandomFloat(ControlPointCHoseRangeMin, ControlPointChoseRangeMax) * x;
		float3 float6 = StartPoint + float5 * num;
		float3 float7 = ChoseUpVector(bulletEntity);
		float3 float8 = math.cross(float7, float5);
		bool flag = RandomUtil.worldRandomFloat(0f, 1f) > 0.5f;
		float num2 = ControlPointOffsetYUpRangeMax - ControlPointOffsetYUpRangeMin;
		float num3 = ControlPointOffsetYDownRangeMax - ControlPointOffsetYDownRangeMin;
		float num4 = num3 / (num2 + num3);
		float3 float9;
		if (RandomUtil.worldRandomFloat(0f, 1f) > num4)
		{
			float num5 = RandomUtil.worldRandomFloat(flag ? 0f : ControlPointOffsetYUpRangeMin, ControlPointOffsetYUpRangeMax);
			float9 = float7 * num5;
		}
		else
		{
			float num6 = RandomUtil.worldRandomFloat(flag ? 0f : ControlPointOffsetYDownRangeMin, ControlPointOffsetYDownRangeMax);
			float9 = float7 * -1f * num6;
		}
		float3 float10 = ((RandomUtil.worldRandomFloat(-1f, 1f) > 0f) ? 1f : (-1f)) * float8 * RandomUtil.worldRandomFloat(flag ? ControlPointOffsetXRangeMin : 0f, ControlPointOffsetXRangeMax);
		return float6 + float9 + float10;
	}

	private float3 ChoseUpVector(Entity bulletEntity)
	{
		float3 up = float3.up;
		uint ownerEntityId = bulletEntity.GetComponent<BulletDataComponent, Game>().OwnerEntityId;
		Entity entity = OwnerWorld.GetEntity(ownerEntityId);
		if (entity == null)
		{
			return up;
		}
		if (entity.HasTag(1001))
		{
			PlayerAimViewComponent component = entity.GetComponent<PlayerAimViewComponent, Game>();
			if (component == null)
			{
				return up;
			}
			return math.mul(quaternion.Euler(math.radians(component.LogicAimRotation)), float3.up);
		}
		if (entity.HasTag(1003))
		{
			TransformRotationComponent component2 = entity.GetComponent<TransformRotationComponent, Game>();
			if (component2 == null)
			{
				return up;
			}
			return math.mul(quaternion.Euler(component2.LogicRotation), float3.up);
		}
		return up;
	}
}
