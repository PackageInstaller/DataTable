#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal abstract class MovementFSMState_DisplacementCurveMove : MovementFSMState_Base
{
	protected CustomDisplacementCurveConfig CustomDisplacementCurveConfig;

	protected DisplacementCurveConfig CurveConfig;

	protected float3 XYZDistance;

	protected float3 XYZCoeff;

	protected quaternion cachedMoveRot;

	protected float3 cachedMoveDisplacement;

	public MovementFSMState_DisplacementCurveMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		CurveConfig = (MovementConfigBase as DisplacementCurveMoveConfig).config;
	}

	public override void SetCustomMoveConfigData(CustomMovementConfigData customMovementConfigData)
	{
		base.SetCustomMoveConfigData(customMovementConfigData);
		CustomDisplacementCurveConfig = customMovementConfigData as CustomDisplacementCurveConfig;
	}

	protected override void OnEnterState()
	{
		if (CustomDisplacementCurveConfig == null)
		{
			Log.Error("[DisplacementCurveMove]custom config is null!");
			return;
		}
		XYZCoeff = ((!CustomConfigIsValid() || CustomDisplacementCurveConfig.config.movementScale.Equals(float3.zero)) ? CurveConfig.MovementScale : CustomDisplacementCurveConfig.config.movementScale);
		if (CustomConfigIsValid() && CustomDisplacementCurveConfig.config.HasTarget)
		{
			float3 logicPosition = GetPawnTransformPositionComponent().LogicPosition;
			XYZDistance.x = 0f;
			XYZDistance.y = CustomDisplacementCurveConfig.config.TargetLocation.y - logicPosition.y;
			XYZDistance.z = math.distance(CustomDisplacementCurveConfig.config.TargetLocation.xz, logicPosition.xz);
			if (CurveConfig.NormalzieX)
			{
				XYZCoeff.x = XYZDistance.x;
			}
			if (CurveConfig.NormalzieY)
			{
				XYZCoeff.y = XYZDistance.y;
			}
			if (CurveConfig.NormalzieZ)
			{
				XYZCoeff.z = XYZDistance.z;
			}
		}
		else if (CurveConfig.AffectedByBuff)
		{
			XYZCoeff *= MoveUtil.GetPawnProceduralMoveSpeedMagnification(World, PawnEntityID);
		}
		DisplacementCurveMoveUtil.GetMoveRot(World, CurveConfig, CustomDisplacementCurveConfig, PawnEntity, out cachedMoveRot);
		DisplacementCurveMoveUtil.CheckRotate(CurveConfig, PawnEntity, cachedMoveRot);
		cachedMoveDisplacement = float3.zero;
		MovementFsmComponent.AirState = EAirState.Suspend;
		if (!CurveConfig.CanRotateWhileMove && World.IsRunningClient())
		{
			PlayerAimViewComponent component = PawnEntity.GetComponent<PlayerAimViewComponent, Game>();
			if (component != null)
			{
				component.RotationMode = ERotationMode.NoRotation;
			}
		}
		ProcessPassiveGroup(_inEnter: true);
	}

	protected override void OnExecute(float dt)
	{
		if (!CheckTransition())
		{
			if (!CurveConfig.CanRotateWhileMove && World.IsRunningClient())
			{
				DisplacementCurveMoveUtil.CheckRotate(CurveConfig, PawnEntity, cachedMoveRot);
			}
			float3 desiredVelocity = DisplacementCurveMoveUtil.GetDesiredVelocity(CurveConfig, XYZCoeff, ref cachedMoveDisplacement, passedTime, cachedMoveRot, dt, GetDuration());
			ApplyVelocityToVelocityComponent(desiredVelocity);
		}
	}

	protected override void OnExitState()
	{
		OnExit();
		ResetValue();
		if (PawnUtil.IsRolePawn(PawnEntity))
		{
			return;
		}
		INavigationAgent navigationAgent = PawnEntity.GetEntityActor<IEntityActor>() as INavigationAgent;
		TransformPositionComponent component = PawnEntity.GetComponent<TransformPositionComponent, Game>();
		if (navigationAgent == null || component == null)
		{
			return;
		}
		IPhysicsService service = World.GetService<IPhysicsService>(EServiceType.PhysicsService);
		ImpactInfo impactInfo = new ImpactInfo();
		INavMeshService service2 = World.GetService<INavMeshService>(EServiceType.ServiceExtend7);
		if (service2 == null)
		{
			navigationAgent.Warp(component.LogicPosition);
			return;
		}
		float3 float5 = component.LogicPosition;
		float3 endTrace = float5 + new float3(0f, -10f, 0f);
		if (service.SingleLineCheck(startTrace: float5 + new float3(0f, 0.1f, 0f), world: World, endTrace: endTrace, traceFlag: PhysicsLayerDefine.GetEnvironmentCheckAllFlag(), impactInfo: ref impactInfo))
		{
			float5 = impactInfo.HitLocation;
		}
		if (!service2.SamplePosition(float5, out var hitPosition, 5f))
		{
			hitPosition = service2.GetClosetPoint(float5);
		}
		navigationAgent.WarpHorizontal(hitPosition);
	}

	protected float GetDuration()
	{
		float duration = CurveConfig.duration;
		if (CustomConfigIsValid() && CustomDisplacementCurveConfig.config.Duration > 0f)
		{
			duration = CustomDisplacementCurveConfig.config.Duration;
		}
		return duration;
	}

	protected virtual bool CheckTransition()
	{
		if (passedTime >= GetDuration())
		{
			return true;
		}
		return false;
	}

	protected virtual void ResetValue()
	{
		cachedMoveRot = quaternion.identity;
	}

	protected new virtual void OnExit()
	{
		ProcessPassiveGroup(_inEnter: false);
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		AccelerationComponent pawnAccelerationComponent = GetPawnAccelerationComponent();
		if (!CurveConfig.InheritFinalVelocity)
		{
			pawnVelocityComponent.DesiredVelocity = float3.zero;
			pawnAccelerationComponent.DesiredAcceleration = float3.zero;
			pawnVelocityComponent.ActualVelocity = float3.zero;
		}
		if (OwnerEntityIsGrounded())
		{
			MovementFsmComponent.AirState = EAirState.Grounded;
		}
		else if (pawnVelocityComponent.DesiredVelocity.y > 0f)
		{
			MovementFsmComponent.AirState = EAirState.Rising;
		}
		else
		{
			MovementFsmComponent.AirState = EAirState.Falling;
		}
	}

	protected virtual void ProcessPassiveGroup(bool _inEnter)
	{
		if (!World.IsRunningClient() || World.IsStandalone)
		{
			int num = ((!CustomConfigIsValid()) ? (-1) : CustomDisplacementCurveConfig.config.PassiveGroupId);
			if (num > 0)
			{
				MoveUtil.ProcessPassiveGroup(World, PawnEntity, num, _inEnter);
			}
		}
	}
}
