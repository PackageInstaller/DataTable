using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class MonsterMovementFSMState_Fly : MovementFSMState_Base
{
	private ICharacterControllerProxy m_ControllerProxy;

	private FlyMoveConfig flyConfig;

	private float curLandSpeed;

	private float curJumpTime;

	private float postLandTime;

	public MonsterMovementFSMState_Fly(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
		m_ControllerProxy = PawnEntityActor as ICharacterControllerProxy;
		flyConfig = MovementConfigBase as FlyMoveConfig;
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransitionFromAny(new Transition<byte>(0, 10, (Transition<byte> t) => OwnerEntityIsFly()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(10, 0, (Transition<byte> transition) => (OwnerEntityIsLanded() && postLandTime <= 0f) || !OwnerEntityIsFly()));
	}

	protected override void OnEnterState()
	{
		MovementFsmComponent.AirState = EAirState.Suspend;
		CharacterControllerProxy?.SetGroundSolvingActivation(active: false);
		curLandSpeed = flyConfig.LandingSpeed;
		curJumpTime = flyConfig.JumpTime;
		postLandTime = flyConfig.LandAnimationLength - flyConfig.LandTime;
		GetMonsterInputComponent()?.SetAgentRadius(0.01f);
	}

	protected override void OnExitState()
	{
		MonsterMovementDataComponent component = PawnEntity.GetComponent<MonsterMovementDataComponent, Game>();
		if (component.Gait == AIGait.Fly)
		{
			component.Gait = AIGait.Walk;
		}
		component.IsLanding = false;
		GetMonsterInputComponent()?.ResetAgentRadius();
	}

	protected override void OnExecute(float dt)
	{
		VelocityComponent component = PawnEntity.GetComponent<VelocityComponent, Game>();
		INavigationAgent monsterInputComponent = GetMonsterInputComponent();
		float3 desiredVelocity = monsterInputComponent.GetDesiredVelocity();
		desiredVelocity.y = 0f;
		float3 position = (PawnEntityActor as ITransformView).GetPosition();
		if (!HasJumped())
		{
			desiredVelocity = DoJump(dt);
		}
		else if (OwnerEntityIsLanded())
		{
			postLandTime -= dt;
			desiredVelocity = default;
		}
		else if (monsterInputComponent.HasArrived())
		{
			desiredVelocity = DoLand(dt);
		}
		else if (position.y < flyConfig.Height)
		{
			desiredVelocity += new float3(0f, flyConfig.RisingSpeed, 0f);
		}
		component.DesiredVelocity = desiredVelocity;
	}

	protected virtual bool OwnerEntityIsFly()
	{
		return PawnEntity.GetComponent<MonsterMovementDataComponent, Game>().Gait == AIGait.Fly;
	}

	private float3 DoJump(float dt)
	{
		float3 result = default;
		curJumpTime -= dt;
		result.y = flyConfig.RisingSpeed;
		return result;
	}

	private float3 DoLand(float dt)
	{
		float3 result = default;
		float height = GetHeight();
		float num = math.abs(flyConfig.LandingSpeed);
		result.y = 0f - num;
		CharacterControllerProxy?.SetGroundSolvingActivation(active: true);
		if (math.abs(height) < num / 2f)
		{
			MonsterMovementDataComponent component = PawnEntity.GetComponent<MonsterMovementDataComponent, Game>();
			curLandSpeed += dt;
			result.y = curLandSpeed;
			if (!component.IsLanding)
			{
				component.IsLanding = num / 2f * flyConfig.LandTime >= math.abs(height);
			}
		}
		if (math.abs(result.y * dt) >= height)
		{
			result.y = (0f - height) / dt;
		}
		return result;
	}

	private bool OwnerEntityIsLanded()
	{
		return math.abs(GetHeight()) < 0.01f;
	}

	private float GetHeight()
	{
		float3 position = (m_ControllerProxy as ITransformView).GetPosition();
		float3 nextPosition = GetMonsterInputComponent().GetNextPosition();
		return position.y - nextPosition.y;
	}

	private bool HasJumped()
	{
		return curJumpTime <= 0f;
	}
}
