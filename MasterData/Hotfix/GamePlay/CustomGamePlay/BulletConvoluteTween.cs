using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 11, 10)]
public class BulletConvoluteTween : BulletTweenBehaviorBase
{
	public float BezierControlPointDistance = 10f;

	public float BezierControlPointXZDistance = 10f;

	public float BezierControlPointP1Y_Bias = 10f;

	public float BezierControlPointP2Y_Bias = -10f;

	public bool bIsRevertConvolute;

	public float3 BezierControlPointP1;

	public float3 BezierControlPointP2;

	public float3 BezierStartPoint;

	private float CurveT;

	private float TotalLength;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		Entity entity = OwnerWorld.GetEntity(bulletEntity.GetComponent<BulletDataComponent, Game>().OwnerEntityId);
		if (entity != null && entity.HasTag(1001))
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, OwnerWorld);
			BezierStartPoint = WeaponUtil.GetFireSocketPosition(OwnerWorld, bulletEntity.GetComponent<BulletDataComponent, Game>().OwnerEntityId, WeaponUtil.GetIsLeftWeaponFire(OwnerWorld, currentWeaponEntity));
		}
		else
		{
			BezierStartPoint = bulletEntity.GetComponent<BulletDataComponent, Game>().Position;
		}
		BezierControlPointDistance = ((paramA.Count > 0) ? ((float)paramA[0] / 1000f) : 10f);
		BezierControlPointXZDistance = ((paramA.Count > 1) ? ((float)paramA[1] / 1000f) : 10f);
		BezierControlPointP1Y_Bias = ((paramA.Count > 2) ? ((float)paramA[2] / 1000f) : 10f);
		BezierControlPointP2Y_Bias = ((paramA.Count > 3) ? ((float)paramA[3] / 1000f) : (-10f));
		bIsRevertConvolute = paramA.Count > 4 && paramA[4] == 1;
		float3 float5 = math.cross(float3.up, bulletEntity.GetComponent<BulletDataComponent, Game>().ForwardVector);
		float3 float6 = BezierStartPoint + bulletEntity.GetComponent<BulletDataComponent, Game>().ForwardVector * BezierControlPointDistance;
		BezierControlPointP1 = float6 + float5 * BezierControlPointXZDistance + float3.up * BezierControlPointP1Y_Bias;
		BezierControlPointP2 = float6 - float5 * BezierControlPointXZDistance + float3.up * BezierControlPointP2Y_Bias;
		if (bIsRevertConvolute)
		{
			BezierControlPointP2 = float6 + float5 * BezierControlPointXZDistance + float3.up * BezierControlPointP1Y_Bias;
			BezierControlPointP1 = float6 - float5 * BezierControlPointXZDistance + float3.up * BezierControlPointP2Y_Bias;
		}
		TotalLength = EstimateBezierCurveLength(100, bulletEntity);
		MoveSpeed = bulletModel.moveSpeed;
		CurveT = 0f;
	}

	protected override void OnReset()
	{
		BezierControlPointDistance = 10f;
		BezierControlPointXZDistance = 10f;
		BezierControlPointP1Y_Bias = 10f;
		BezierControlPointP2Y_Bias = -10f;
		bIsRevertConvolute = false;
		BezierControlPointP1 = float3.zero;
		BezierControlPointP2 = float3.zero;
		BezierStartPoint = float3.zero;
		CurveT = 0f;
		TotalLength = 0f;
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		BulletDataComponent component = OwnerWorld.GetEntity(BulletEntityId).GetComponent<BulletDataComponent, Game>();
		if (CurveT < 1f)
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(OwnerWorld.GetEntity(component.OwnerEntityId), OwnerWorld);
			float3 fireSocketPosition = WeaponUtil.GetFireSocketPosition(OwnerWorld, component.OwnerEntityId, WeaponUtil.GetIsLeftWeaponFire(OwnerWorld, currentWeaponEntity));
			float3 float5 = CalculateCubicBezierPoint(CurveT, BezierStartPoint, BezierControlPointP1, BezierControlPointP2, fireSocketPosition);
			float num = MoveSpeed / TotalLength * OwnerWorld.CurrentFrameCommandFrameInterval;
			CurveT += num;
			if (CurveT > 1f)
			{
				float5 = fireSocketPosition;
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

	private float3 CalculateCubicBezierPoint(float t, float3 p0, float3 p1, float3 p2, float3 p3)
	{
		float num = 1f - t;
		float num2 = t * t;
		float num3 = num * num;
		float num4 = num3 * num;
		float num5 = num2 * t;
		return num4 * p0 + 3f * num3 * t * p1 + 3f * num * num2 * p2 + num5 * p3;
	}

	private float EstimateBezierCurveLength(int sampleCount, Entity bulletBase)
	{
		float num = 0f;
		float3 x = BezierStartPoint;
		BulletDataComponent component = bulletBase.GetComponent<BulletDataComponent, Game>();
		for (int i = 1; i <= sampleCount; i++)
		{
			float t = (float)i / (float)sampleCount;
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(OwnerWorld.GetEntity(component.OwnerEntityId), OwnerWorld);
			float3 fireSocketPosition = WeaponUtil.GetFireSocketPosition(OwnerWorld, component.OwnerEntityId, WeaponUtil.GetIsLeftWeaponFire(OwnerWorld, currentWeaponEntity));
			float3 float5 = CalculateCubicBezierPoint(t, BezierStartPoint, BezierControlPointP1, BezierControlPointP2, fireSocketPosition);
			num += math.distance(x, float5);
			x = float5;
		}
		return num;
	}
}
