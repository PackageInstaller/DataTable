using System;
using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public abstract class MoveFSMState_Base : State<byte>, IMoveFsmState
{
	protected const float MIN_TICK_TIME = 1E-06f;

	public const float SmallNumber = 1E-08f;

	public const float KindaSmallNumber = 0.0001f;

	protected const float BrakeToStopVelocity = 0.1f;

	protected float passedTime;

	public static bool IsDebugMode;

	protected World World;

	protected Entity entity;

	protected uint PawnEntityID;

	protected IKinematicCharacterControllerProxy? CharacterControllerProxy;

	protected CombatBasePawnActor _combatBasePawnActor;

	public MovementConfigBase MovementConfigBase;

	public CustomMovementConfigData CustomMovementConfigData;

	protected float MaxFallingSpeed = 100f;

	protected IEntityActor PawnEntityActor;

	protected bool IsAutonomousEntity;

	private bool receivedExitRequest;

	private float brakeTime;

	protected CombatBasePawnActor CombatBasePawnActor
	{
		get
		{
			if (_combatBasePawnActor == null)
			{
				_combatBasePawnActor = PawnEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor as CombatBasePawnActor;
			}
			return _combatBasePawnActor;
		}
	}

	protected Entity PawnEntity
	{
		get
		{
			if (entity == null)
			{
				RefreshEntity();
			}
			return entity;
		}
	}

	private void RefreshEntity()
	{
		entity = World.GetEntity(PawnEntityID);
		_ = entity;
	}

	public virtual void InitCustomMovementConfigData()
	{
	}

	public virtual bool IsValid()
	{
		return true;
	}

	protected VelocityComponent GetPawnVelocityComponent()
	{
		Entity pawnEntity = PawnEntity;
		if (pawnEntity == null)
		{
			return null;
		}
		VelocityComponent component = pawnEntity.GetComponent<VelocityComponent, Game>();
		if (component == null)
		{
			return null;
		}
		return component;
	}

	protected bool OwnerEntityIsGrounded()
	{
		if (CharacterControllerProxy != null)
		{
			return CharacterControllerProxy.GetIsGrounded();
		}
		return GetPawnVelocityComponent()?.IsGrounded ?? false;
	}

	protected float3 GetGravity()
	{
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		if (pawnVelocityComponent.UseOverrideGravity)
		{
			return pawnVelocityComponent.OverrideGravity;
		}
		return pawnVelocityComponent.BaseGravity;
	}

	protected float3 AddGravity(float3 initialVelocity, float deltaTime)
	{
		float3 float5 = initialVelocity;
		if (deltaTime > 0f)
		{
			float3 gravity = GetGravity();
			float5 -= gravity * deltaTime;
			float num = math.abs(MaxFallingSpeed);
			if (math.sqrMagnitude(float5) > num * num)
			{
				float3 float6 = math.normalize(gravity);
				if (math.dot(float5, float6) > num)
				{
					float5 = MoveUtil.ProjectOnPlane(float5, float6) + float6 * num;
				}
			}
		}
		return float5;
	}

	protected AdditiveMovementFSMComponent GetPawnAdditiveMovementFSMComponent()
	{
		Entity pawnEntity = PawnEntity;
		if (pawnEntity == null)
		{
			return null;
		}
		AdditiveMovementFSMComponent component = pawnEntity.GetComponent<AdditiveMovementFSMComponent, Game>();
		if (component == null)
		{
			return null;
		}
		return component;
	}

	protected MovementFSMComponent GetPawnMovementFSMComponent()
	{
		Entity pawnEntity = PawnEntity;
		if (pawnEntity == null)
		{
			return null;
		}
		MovementFSMComponent component = pawnEntity.GetComponent<MovementFSMComponent, Game>();
		if (component == null)
		{
			return null;
		}
		return component;
	}

	protected AccelerationComponent GetPawnAccelerationComponent()
	{
		Entity pawnEntity = PawnEntity;
		if (pawnEntity == null)
		{
			return null;
		}
		AccelerationComponent component = pawnEntity.GetComponent<AccelerationComponent, Game>();
		if (component == null)
		{
			return null;
		}
		return component;
	}

	protected MoveFSMState_Base(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base((Action<State<byte, string>>)null, (Action<State<byte, string>>)null, (Action<State<byte, string>>)null, (Func<State<byte, string>, bool>)null, false, false)
	{
		World = w;
		PawnEntityID = entity.ID;
		PawnEntityActor = PawnEntity.GetEntityActor<IEntityActor>();
		if (CharacterControllerProxy == null)
		{
			CharacterControllerProxy = PawnEntityActor as IKinematicCharacterControllerProxy;
		}
		IsAutonomousEntity = isAutonomous;
		SetMoveConfig(movementConfig);
		if (FsmShouldUpdate())
		{
			AddTransition();
		}
		passedTime = 0f;
		InitCustomMovementConfigData();
	}

	public virtual void AddTransition()
	{
	}

	public virtual void SetMoveConfig(MovementConfigBase movementConfig)
	{
		MovementConfigBase = movementConfig;
	}

	public virtual void SetCustomMoveConfigData(CustomMovementConfigData customMovementConfigData)
	{
		CustomMovementConfigData = customMovementConfigData;
	}

	public sealed override void OnEnter()
	{
		base.OnEnter();
		CommonOnEnterState();
		if (FsmShouldUpdate())
		{
			if (IsDebugMode)
			{
				PawnUtil.IsRolePawn(PawnEntity);
			}
			passedTime = 0f;
			SetDefaultSubMoveState();
			OnEnterState();
		}
	}

	public sealed override void OnExit()
	{
		base.OnExit();
		CommonOnExitState();
		if (FsmShouldUpdate())
		{
			passedTime = 0f;
			ResetSubMoveState();
			OnExitState();
			if (IsDebugMode)
			{
				PawnUtil.IsRolePawn(PawnEntity);
			}
			if (CustomMovementConfigData != null)
			{
				CustomMovementConfigData.Reset();
			}
		}
	}

	protected bool CustomConfigIsValid()
	{
		return CustomMovementConfigData != null;
	}

	protected virtual void SetDefaultSubMoveState()
	{
	}

	protected virtual void ResetSubMoveState()
	{
	}

	protected virtual void OnExitState()
	{
	}

	protected virtual void CommonOnExitState()
	{
	}

	protected bool FsmShouldUpdate()
	{
		if (MovementConfigBase == null)
		{
			return false;
		}
		bool flag = false;
		flag = MovementConfigBase.fsmUpdateMode switch
		{
			FSMUpdateMode.Autonomous => IsAutonomousEntity, 
			FSMUpdateMode.Client => World.IsRunningClient(), 
			FSMUpdateMode.Server => World.IsRunningDedicatedServer() | World.IsRunningSimlateDedicatedServer(), 
			_ => true, 
		};
		if (flag)
		{
			RefreshEntity();
		}
		return flag;
	}

	public sealed override void OnLogic(float dt)
	{
		base.OnLogic(dt);
		passedTime += dt;
		if (FsmShouldUpdate())
		{
			OnExecute(dt);
			AfterExecute(dt);
		}
	}

	public sealed override void OnExitRequest()
	{
		base.OnExitRequest();
		if (!receivedExitRequest)
		{
			receivedExitRequest = true;
			brakeTime = passedTime;
		}
	}

	protected virtual void OnEnterState()
	{
	}

	protected virtual void CommonOnEnterState()
	{
	}

	protected virtual void OnExecute(float dt)
	{
	}

	protected virtual void AfterExecute(float dt)
	{
	}

	public virtual void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
	}

	public virtual void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
	}

	public virtual void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
	{
	}

	public virtual void OnDiscreteCollisionDetected(Collider hitCollider)
	{
	}
}
