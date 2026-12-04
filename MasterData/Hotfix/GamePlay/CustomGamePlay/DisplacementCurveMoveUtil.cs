using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public static class DisplacementCurveMoveUtil
{
	public static float3 GetDesiredVelocity(DisplacementCurveConfig config, float3 xyzCoeff, ref float3 lastFrameDisplacement, float passedTime, quaternion moveRot, float dt, float duration = 0f, bool showLog = false)
	{
		if (duration == 0f)
		{
			duration = config.duration;
		}
		if (duration <= 0f)
		{
			return float3.zero;
		}
		float3 v = CalcDesiredVelocity(config, xyzCoeff, duration, ref lastFrameDisplacement, passedTime, dt);
		return math.mul(moveRot, v);
	}

	private static float3 CalcDesiredVelocity(DisplacementCurveConfig config, float3 xyzCoeff, float duration, ref float3 lastFrameDisplacement, float passedTime, float deltaTime)
	{
		float curveTime = passedTime / duration;
		float x = CalcAxisSampleOffset(config.axisXCurve, xyzCoeff.x, ref lastFrameDisplacement.x, curveTime);
		float y = CalcAxisSampleOffset(config.axisYCurve, xyzCoeff.y, ref lastFrameDisplacement.y, curveTime);
		float z = CalcAxisSampleOffset(config.axisZCurve, xyzCoeff.z, ref lastFrameDisplacement.z, curveTime);
		return new float3(x, y, z) / deltaTime;
	}

	private static float CalcAxisSampleOffset(AnimationCurve curve, float coeff, ref float lastFrameDisplacement1D, float curveTime)
	{
		if (curve == null || curve.length < 1)
		{
			return 0f;
		}
		float num = curve.Evaluate(curveTime) * coeff;
		float result = num - lastFrameDisplacement1D;
		lastFrameDisplacement1D = num;
		return result;
	}

	public static void CheckRotate(DisplacementCurveConfig curveConfig, Entity pawnEntity, quaternion moveRot)
	{
		if (curveConfig.forceRotate)
		{
			TransformRotationComponent component = pawnEntity.GetComponent<TransformRotationComponent, Game>();
			float3 logicRotation = math.degrees(moveRot.ToEular());
			logicRotation.x = 0f;
			component.LogicRotation = logicRotation;
		}
	}

	public static void GetMoveRot(World world, DisplacementCurveConfig curveConfig, CustomDisplacementCurveConfig customMovementConfigData, Entity pawnEntity, out quaternion cachedMoveRot)
	{
		if (PawnUtil.IsRolePawn(pawnEntity))
		{
			PlayerGetMoveRot(world, curveConfig, customMovementConfigData, pawnEntity, out cachedMoveRot);
		}
		else
		{
			MonsterGetMoveRot(curveConfig, customMovementConfigData, pawnEntity, out cachedMoveRot);
		}
	}

	private static AdditiveMovementComponent GetAdditiveMoveComponent(Entity pawnEntity)
	{
		return pawnEntity.GetComponent<AdditiveMovementComponent, Game>();
	}

	private static void PlayerGetMoveRot(World world, DisplacementCurveConfig curveConfig, CustomDisplacementCurveConfig customDisplacementCurveConfig, Entity pawnEntity, out quaternion moveRot)
	{
		TransformRotationComponent component = pawnEntity.GetComponent<TransformRotationComponent, Game>();
		PlayerAimViewComponent component2 = pawnEntity.GetComponent<PlayerAimViewComponent, Game>();
		quaternion identity = quaternion.identity;
		float3 v = float3.forward;
		switch (curveConfig.moveRotationMode)
		{
		case DisplacementCurveConfig.EMoveRotationMode.InputRotation:
		{
			identity = MoveUtil.GetQuaternion(component2.LogicAimRotation);
			float2 float5 = MovementUtils.PlayerGetInputAxis(world, pawnEntity);
			if (float5.x != 0f || float5.y != 0f)
			{
				v = new float3(float5.x, 0f, float5.y);
			}
			break;
		}
		case DisplacementCurveConfig.EMoveRotationMode.TransformRotation:
			identity = MoveUtil.GetQuaternion(component.LogicRotation);
			break;
		case DisplacementCurveConfig.EMoveRotationMode.ControllerRotation:
			identity = MoveUtil.GetQuaternion(component2.LogicAimRotation);
			break;
		case DisplacementCurveConfig.EMoveRotationMode.CustomRotation:
			identity = MoveUtil.GetQuaternion(customDisplacementCurveConfig.config.customMoveRotationEuler);
			break;
		}
		float3 float6 = math.mul(identity, v);
		if (!curveConfig.baseOnPlaneNormal.ToFloat3().Equals(float3.zero))
		{
			float6 = MoveUtil.ProjectOnPlane(float6, curveConfig.baseOnPlaneNormal.ToFloat3());
		}
		moveRot = quaternion.LookRotation(float6, float3.up);
	}

	private static void MonsterGetMoveRot(DisplacementCurveConfig curveConfig, CustomDisplacementCurveConfig customDisplacementCurveConfig, Entity pawnEntity, out quaternion moveRot)
	{
		TransformRotationComponent component = pawnEntity.GetComponent<TransformRotationComponent, Game>();
		quaternion q = quaternion.identity;
		float3 forward = float3.forward;
		INavigationAgent navigationAgent = pawnEntity.GetEntityActor<IEntityActor>() as INavigationAgent;
		navigationAgent?.StopMovement();
		switch (curveConfig.moveRotationMode)
		{
		case DisplacementCurveConfig.EMoveRotationMode.InputRotation:
			if (navigationAgent != null)
			{
				float3 velocity = navigationAgent.GetVelocity();
				velocity.y = 0f;
				if ((double)math.sqrMagnitude(velocity) < 1E-05)
				{
					q = MoveUtil.GetQuaternion(component.LogicRotation);
					break;
				}
				velocity = math.normalize(velocity);
				q = quaternion.LookRotation(velocity, float3.up);
			}
			break;
		case DisplacementCurveConfig.EMoveRotationMode.TransformRotation:
			q = MoveUtil.GetQuaternion(component.LogicRotation);
			break;
		case DisplacementCurveConfig.EMoveRotationMode.ControllerRotation:
			if (pawnEntity.GetEntityActor<IEntityActor>() is IController controller)
			{
				q = controller.GetControlRotation();
			}
			break;
		case DisplacementCurveConfig.EMoveRotationMode.CustomRotation:
			q = MoveUtil.GetQuaternion(customDisplacementCurveConfig.config.customMoveRotationEuler);
			break;
		}
		float3 float5 = math.mul(q, forward);
		if (!curveConfig.baseOnPlaneNormal.ToFloat3().Equals(float3.zero))
		{
			float5 = MoveUtil.ProjectOnPlane(float5, curveConfig.baseOnPlaneNormal.ToFloat3());
		}
		moveRot = quaternion.LookRotation(float5, float3.up);
	}
}
