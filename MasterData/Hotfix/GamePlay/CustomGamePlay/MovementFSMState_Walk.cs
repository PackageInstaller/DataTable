#define LOG_PUBLISH
using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class MovementFSMState_Walk : MovementFSMState_Base
{
	protected WalkMoveConfig _walkMoveConfig;

	protected MaxSpeedConfig currentMaxSpeedConfig;

	public MovementFSMState_Walk(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(1, 0, (Transition<byte> t) => OwnerEntityIsIdle()));
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		if (movementConfig == null)
		{
			movementConfig = new WalkMoveConfig(isDefault: true);
			Log.Error("SetMoveConfig WalkMoveConfig null ,use default--------请检查配置");
		}
		else
		{
			_walkMoveConfig = movementConfig as WalkMoveConfig;
		}
	}

	protected override void OnEnterState()
	{
		base.OnEnterState();
	}

	public override void OnUpdate(float dt)
	{
		AudioUtil.UpdateWalkingAudio(World, PawnEntity);
	}

	protected override void OnExecute(float dt)
	{
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		AccelerationComponent pawnAccelerationComponent = GetPawnAccelerationComponent();
		bool flag = _walkMoveConfig.useSeparateSpeed && OwnerEntityIsRaiseGun();
		bool flag2 = _walkMoveConfig.useSeparateSpeed && OwnerEntityIsGallop();
		bool flag3 = _walkMoveConfig.useSeparateSpeed && OwnerEntityIsGeneralAdsOrAimState();
		bool isFireState = _walkMoveConfig.useSeparateSpeed && OwnerEntityIsFireState();
		if (flag2)
		{
			MovementFsmComponent.SubMoveState = ESubMoveState.Walk_Gallop;
		}
		else if (flag3)
		{
			MovementFsmComponent.SubMoveState = ESubMoveState.Walk_Aim;
		}
		else if (flag)
		{
			MovementFsmComponent.SubMoveState = ESubMoveState.Walk_HipFire;
		}
		else if (GetIsSprint())
		{
			MovementFsmComponent.SubMoveState = ESubMoveState.Walk_Sprint;
		}
		else
		{
			MovementFsmComponent.SubMoveState = ESubMoveState.Walk_Normal;
		}
		pawnAccelerationComponent.DesiredAcceleration = GetInputAcceleration();
		float3 velocity = GetVelocity(pawnAccelerationComponent, pawnVelocityComponent, dt, new WalkMoveConfig.WalkVelocityParam
		{
			IsAimState = flag3,
			IsGallop = flag2,
			IsFireState = isFireState,
			IsRaiseGun = flag
		});
		ApplyVelocityToVelocityComponent(velocity, pawnVelocityComponent, checkCanUnGround: false);
	}

	protected virtual float3 GetVelocity(AccelerationComponent accelerationComponent, VelocityComponent velocityComponent, float dt, WalkMoveConfig.WalkVelocityParam param)
	{
		return float3.zero;
	}

	public virtual float3 GetInputAcceleration()
	{
		return float3.zero;
	}

	private bool OwnerEntityIsRaiseGun()
	{
		if (PawnUtil.IsRolePawn(PawnEntity))
		{
			PlayerCurrentWeaponComponent component = PawnEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			if (component != null)
			{
				Entity entity = World.GetEntity(component.CurrentWeaponEntityId);
				if (entity != null)
				{
					return WeaponStateUtil.WeaponStateIsRaisingGun(entity);
				}
			}
		}
		else if (PawnUtil.IsMonster(PawnEntity))
		{
			return GetMonsterRotationComponent().RotationMode == AIRotationMode.Aiming;
		}
		return false;
	}

	private bool OwnerEntityIsGallop()
	{
		if (PawnUtil.IsRolePawn(PawnEntity))
		{
			SpecialMoveComponent pawnSpecialMoveComponent = MovementUtils.GetPawnSpecialMoveComponent(PawnEntity);
			if (pawnSpecialMoveComponent != null)
			{
				return pawnSpecialMoveComponent.IsGallop;
			}
		}
		return false;
	}

	private bool OwnerEntityIsGeneralAdsOrAimState()
	{
		if (PawnUtil.IsRolePawn(PawnEntity))
		{
			PlayerCurrentWeaponComponent component = PawnEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			if (component != null)
			{
				Entity entity = World.GetEntity(component.CurrentWeaponEntityId);
				if (entity != null)
				{
					return WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(entity);
				}
			}
		}
		else if (PawnUtil.IsMonster(PawnEntity))
		{
			return GetMonsterRotationComponent().RotationMode == AIRotationMode.Aiming;
		}
		return false;
	}

	private bool OwnerEntityIsFireState()
	{
		if (PawnUtil.IsRolePawn(PawnEntity))
		{
			PlayerCurrentWeaponComponent component = PawnEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			if (component != null)
			{
				Entity entity = World.GetEntity(component.CurrentWeaponEntityId);
				if (entity != null)
				{
					return WeaponStateUtil.GetWeaponBaseState(entity) == EWeaponMainStateType.WS_Fire;
				}
			}
		}
		else if (PawnUtil.IsMonster(PawnEntity))
		{
			return GetMonsterRotationComponent().RotationMode == AIRotationMode.Aiming;
		}
		return false;
	}

	public float3 GetBaseDesiredVelocity()
	{
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		return new float3(pawnVelocityComponent.ActualVelocity.x, pawnVelocityComponent.ActualVelocity.y, pawnVelocityComponent.ActualVelocity.z);
	}

	protected virtual bool GetIsSprint()
	{
		return math.length(GetOwnerEntityInputAxis()) >= _walkMoveConfig.sprintNormalizedThreshHold;
	}

	protected EMovementDirection GetMovementDirection()
	{
		return CalculateMovementDirection();
	}

	protected float PlayerGetMaxSpeed(EMovementDirection currentMovementDirection, WalkMoveConfig.WalkVelocityParam param, float dt)
	{
		MaxSpeedConfig maxSpeedConfig;
		if (param.IsGallop)
		{
			maxSpeedConfig = _walkMoveConfig.GallopMaxSpeedConfig;
		}
		else if (param.IsFireState)
		{
			maxSpeedConfig = (param.IsAimState ? _walkMoveConfig.AimFireMaxSpeedConfig : _walkMoveConfig.HipFireMaxSpeedConfig);
		}
		else if (param.IsRaiseGun)
		{
			maxSpeedConfig = (param.IsAimState ? _walkMoveConfig.aimingMaxSpeedConfig : _walkMoveConfig.HipFireMaxSpeedConfig);
		}
		else
		{
			maxSpeedConfig = _walkMoveConfig.normalMaxSpeedConfig;
		}
		if (currentMaxSpeedConfig == null)
		{
			currentMaxSpeedConfig = new MaxSpeedConfig(maxSpeedConfig);
		}
		else
		{
			currentMaxSpeedConfig.LerpTo(maxSpeedConfig, dt);
		}
		float directionSpeed = currentMaxSpeedConfig.GetDirectionSpeed(currentMovementDirection);
		directionSpeed = math.max(0f, MoveUtil.GetPawnSpeed(World, PawnEntityID, directionSpeed));
		GetPawnVelocityComponent().DesiredMaxSpeed = directionSpeed;
		return directionSpeed;
	}

	private EMovementDirection CalculateMovementDirection()
	{
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		PlayerAimViewComponent pawnAimViewComponent = GetPawnAimViewComponent();
		float3 lastFrameDesiredVelocity = pawnVelocityComponent.LastFrameDesiredVelocity;
		if (!lastFrameDesiredVelocity.Equals(float3.zero))
		{
			float3 logicAimRotation = pawnAimViewComponent.LogicAimRotation;
			float num = math.degrees(math.atan2(lastFrameDesiredVelocity.x, lastFrameDesiredVelocity.z)) - logicAimRotation.y;
			num = ((num < 0f) ? (num + 360f) : num);
			return CalculateQuadrant(num);
		}
		return EMovementDirection.Forward;
	}

	private EMovementDirection CalculateQuadrant(float Angle)
	{
		if (Angle < 60f || Angle > 300f)
		{
			return EMovementDirection.Forward;
		}
		if (Angle > 135f && Angle < 235f)
		{
			return EMovementDirection.Backward;
		}
		if (Angle < 180f)
		{
			return EMovementDirection.Right;
		}
		return EMovementDirection.Left;
	}
}
