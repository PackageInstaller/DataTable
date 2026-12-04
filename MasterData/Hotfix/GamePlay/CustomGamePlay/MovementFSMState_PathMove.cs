using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class MovementFSMState_PathMove : MovementFSMState_Base
{
	private PathMoveConfig _pathMoveConfig;

	private int currentPointIndex;

	private float3 startPoint;

	public MovementFSMState_PathMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(5, 0, (Transition<byte> t) => PathIsEnding() && OwnerEntityIsIdle()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(5, 1, (Transition<byte> t) => PathIsEnding() && HasMoveInput()));
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		_pathMoveConfig = MovementConfigBase as PathMoveConfig;
	}

	protected override void OnEnterState()
	{
		TransformPositionComponent pawnTransformPositionComponent = GetPawnTransformPositionComponent();
		startPoint = pawnTransformPositionComponent.LogicPosition;
		currentPointIndex = 0;
	}

	protected override void OnExecute(float dt)
	{
		if (!PathIsEnding())
		{
			TransformPositionComponent pawnTransformPositionComponent = GetPawnTransformPositionComponent();
			if (math.distance(pawnTransformPositionComponent.LogicPosition, GetNextPoint()) < 0.1f)
			{
				currentPointIndex++;
			}
			float3 float5 = GetNextPoint() - pawnTransformPositionComponent.LogicPosition;
			GetPawnVelocityComponent().DesiredVelocity = float5 * _pathMoveConfig.speedCurve.Evaluate(passedTime);
		}
	}

	private float3 GetNextPoint()
	{
		return startPoint + _pathMoveConfig.followPath[currentPointIndex + 1];
	}

	private bool PathIsEnding()
	{
		return currentPointIndex >= _pathMoveConfig.followPath.Count;
	}
}
