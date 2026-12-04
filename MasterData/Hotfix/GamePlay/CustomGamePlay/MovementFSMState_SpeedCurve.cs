using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class MovementFSMState_SpeedCurve : MovementFSMState_Base
{
	private SpeedCurveMoveConfig _speedCurveMoveConfig;

	public MovementFSMState_SpeedCurve(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(4, 0, (Transition<byte> t) => SpeedCurveIsEnding() && OwnerEntityIsIdle()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(4, 1, (Transition<byte> t) => SpeedCurveIsEnding() && HasMoveInput()));
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		_speedCurveMoveConfig = MovementConfigBase as SpeedCurveMoveConfig;
	}

	protected override void OnEnterState()
	{
		GetPawnVelocityComponent().DesiredVelocity = _speedCurveMoveConfig.moveDir * _speedCurveMoveConfig.speedCurve.Evaluate(0f);
		if (World.IsRunningDedicatedServer() && PawnEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorRole combatActorRole)
		{
			combatActorRole.SetRoleInterpolateEnable(enableInterpolate: true, 10f);
		}
	}

	protected override void OnExitState()
	{
		base.OnExitState();
		if (World.IsRunningDedicatedServer() && PawnEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorRole combatActorRole)
		{
			combatActorRole.SetRoleInterpolateEnable(enableInterpolate: true);
		}
	}

	protected override void OnExecute(float dt)
	{
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		pawnVelocityComponent.DesiredVelocity = math.normalize(pawnVelocityComponent.DesiredVelocity) * _speedCurveMoveConfig.speedCurve.Evaluate(passedTime);
	}

	private bool SpeedCurveIsEnding()
	{
		return passedTime >= (float)_speedCurveMoveConfig.speedCurve.length;
	}
}
