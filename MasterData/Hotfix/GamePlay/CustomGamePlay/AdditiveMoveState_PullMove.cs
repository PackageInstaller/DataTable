using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using Entitas;

namespace CustomGamePlay;

internal class AdditiveMoveState_PullMove : AdditiveMoveState_Base
{
	protected bool startCheckGroundHit;

	private AdditivePullMoveConfig _pullMoveConfig;

	public AdditiveMoveState_PullMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		if (movementConfig is AdditivePullMoveConfig pullMoveConfig)
		{
			_pullMoveConfig = pullMoveConfig;
		}
	}

	protected override void OnEnterState()
	{
		base.OnEnterState();
	}

	protected override void OnExecute(float dt)
	{
		Entity entity = World.GetEntity(_pullMoveConfig.casterEntityId);
		if (entity == null)
		{
			fsm.RequestStateChange(0, forceInstantly: true);
			return;
		}
		TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
		TransformPositionComponent pawnTransformPositionComponent = GetPawnTransformPositionComponent();
		float3 float5 = math.normalize(component.LogicPosition - pawnTransformPositionComponent.LogicPosition);
		if (!_pullMoveConfig.baseOnPlaneNormal.ToFloat3().Equals(float3.zero))
		{
			float5 = MoveUtil.ProjectOnPlane(float5, _pullMoveConfig.baseOnPlaneNormal.ToFloat3());
		}
		GetPawnAdditiveMoveComponent().AdditiveVelocity = float5 * _pullMoveConfig.pullSpeed;
	}

	protected override void OnExitState()
	{
		base.OnExitState();
	}
}
