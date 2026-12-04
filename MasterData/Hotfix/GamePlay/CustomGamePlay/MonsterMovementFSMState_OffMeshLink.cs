using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class MonsterMovementFSMState_OffMeshLink : MovementFSMState_Base
{
	private INavigationAgent _navigationAgent;

	private float3 _verticalSpeed;

	private float3 _horizontalSpeed;

	private float _gravity;

	private float _duration;

	private float3 _endPos;

	private OffMeshLinkMoveConfig _config;

	public MonsterMovementFSMState_OffMeshLink(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
		_config = movementConfig as OffMeshLinkMoveConfig;
		_navigationAgent = GetMonsterAgent();
		_gravity = _navigationAgent.GetGravity();
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransitionFromAny(new Transition<byte>(0, 14, (Transition<byte> t) => IsOnNavMesh()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(14, 0, (Transition<byte> t) => !IsOnNavMesh()));
	}

	protected override void OnEnterState()
	{
		base.OnEnterState();
		MovementFsmComponent.AirState = EAirState.Suspend;
		CharacterControllerProxy?.SetGroundSolvingActivation(active: false);
		CharacterControllerProxy?.SetMovementSolveActive(enable: false);
		float3 logicPosition = PawnEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float3 endPos = _navigationAgent.GetEndPos();
		_endPos = _navigationAgent.GetEndPos();
		float num = math.max(_config.Speed, _navigationAgent.GetMaxSpeed());
		float3 float5 = endPos - logicPosition;
		float5.y = 0f;
		_horizontalSpeed = math.normalize(float5) * num;
		float num2 = math.length(float5);
		(PawnEntityActor as ITransformView)?.SetRotation(quaternion.LookRotation(float5, math.up()));
		if (num2 > 0f && num > 0f)
		{
			_duration = num2 / num;
			num = (endPos.y - logicPosition.y + 0.5f * _gravity * _duration * _duration) / _duration;
			_verticalSpeed = new float3(0f, num, 0f);
			_navigationAgent.OnOffMeshLinkStart();
		}
		else
		{
			_navigationAgent.CompleteOffMeshLink();
		}
	}

	protected override void OnExecute(float dt)
	{
		base.OnExecute(dt);
		VelocityComponent component = PawnEntity.GetComponent<VelocityComponent, Game>();
		_verticalSpeed.y -= _gravity * dt;
		component.DesiredVelocity = _verticalSpeed + _horizontalSpeed;
		_duration -= dt;
		if (_duration < 0f)
		{
			_navigationAgent.CompleteOffMeshLink();
			if (_navigationAgent.SamplePosition(_endPos, out var samplePosition))
			{
				_navigationAgent.Warp(samplePosition);
			}
		}
	}

	protected override void OnExitState()
	{
		base.OnExitState();
		MovementFsmComponent.AirState = EAirState.Grounded;
		CharacterControllerProxy?.SetMovementSolveActive(enable: true);
	}

	private bool IsOnNavMesh()
	{
		return _navigationAgent.GetIsOnOffMeshLink();
	}
}
