using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public static class MovementUtils
{
	public struct VelocityConfigInfo
	{
		public float3 Acceleration;

		public float MaxAcceleration;

		public float MaxSpeed;

		public float Friction;

		public BrakingConfig BrakingConfig;

		public bool MaintainHorizontalVelocity;
	}

	private const float MIN_TICK_TIME = 1E-06f;

	private const float SmallNumber = 1E-08f;

	private const float KindaSmallNumber = 0.0001f;

	private const float BrakeToStopVelocity = 0.1f;

	public static readonly float2 AutoRunInput = new float2(0f, 1f);

	public static readonly float2 LAutoDashInput = new float2(-1f, 0f);

	public static readonly float2 RAutoDashInput = new float2(1f, 0f);

	public static float2 PlayerGetInputAxis(World world, Entity pawnEntity)
	{
		SpecialMoveComponent component = pawnEntity.GetComponent<SpecialMoveComponent, Game>();
		if (component.IsAutoRunning)
		{
			return AutoRunInput;
		}
		if (component.IsLAutoDash)
		{
			return LAutoDashInput;
		}
		if (component.IsRAutoDash)
		{
			return RAutoDashInput;
		}
		PlayerInputComponent pawnPlayerInputComponent = GetPawnPlayerInputComponent(world, pawnEntity);
		if (pawnPlayerInputComponent == null)
		{
			return float2.zero;
		}
		if (component.IsGallop)
		{
			return new float2(0f, pawnPlayerInputComponent.InputAxisMove.y);
		}
		return pawnPlayerInputComponent.InputAxisMove;
	}

	public static SpecialMoveComponent GetPawnSpecialMoveComponent(Entity pawnEntity)
	{
		return pawnEntity.GetComponent<SpecialMoveComponent, Game>();
	}

	public static PlayerInputComponent GetPawnPlayerInputComponent(World world, Entity pawnEntity)
	{
		if (pawnEntity.HasTag(1001))
		{
			Entity playerEntityByRoleEntity = PawnUtil.GetPlayerEntityByRoleEntity(world, pawnEntity);
			if (playerEntityByRoleEntity != null)
			{
				return playerEntityByRoleEntity.GetComponent<PlayerInputComponent, Game>();
			}
		}
		return pawnEntity.GetComponent<PlayerInputComponent, Game>();
	}

	public static void CalcVelocity(ref float3 desiredVelocity, VelocityConfigInfo info, float dt)
	{
		float num = ComputeAnalogInputModifier(info.MaxAcceleration, info.Acceleration);
		desiredVelocity = MaintainHorizontalGroundVelocity(info.MaintainHorizontalVelocity, desiredVelocity);
		float num2 = math.max(0f, info.Friction);
		float num3 = math.max(info.MaxSpeed * num, 0f);
		bool flag = info.Acceleration.Equals(float3.zero);
		bool flag2 = IsExceedingMaxSpeed(num3, desiredVelocity);
		if (flag | flag2)
		{
			float3 float5 = desiredVelocity;
			float inFriction = (info.BrakingConfig.bUseSeparateBrakingFriction ? info.BrakingConfig.brakingFriction : num2);
			ApplyVelocityBraking(ref desiredVelocity, dt, inFriction, info.BrakingConfig);
			if (flag2 && math.sqrMagnitude(desiredVelocity) < num3 * num3 && math.dot(info.Acceleration, float5) > 0f)
			{
				desiredVelocity = math.normalize(float5) * num3;
			}
		}
		else if (!flag)
		{
			float3 float6 = math.normalize(info.Acceleration);
			float num4 = math.length(desiredVelocity);
			desiredVelocity -= (desiredVelocity - float6 * num4) * math.min(dt * num2, 1f);
		}
		if (!flag)
		{
			float maxLength = (IsExceedingMaxSpeed(num3, desiredVelocity) ? math.length(desiredVelocity) : num3);
			desiredVelocity += info.Acceleration * dt;
			desiredVelocity = ClampMagnitude(desiredVelocity, maxLength);
		}
	}

	private static bool IsExceedingMaxSpeed(float maxSpeed, float3 velocity)
	{
		maxSpeed = math.max(0f, maxSpeed);
		float num = maxSpeed * maxSpeed;
		float num2 = 1.01f;
		return math.sqrMagnitude(velocity) > num * num2;
	}

	private static float ComputeAnalogInputModifier(float maxAccel, float3 currentAcceleration)
	{
		if (math.sqrMagnitude(currentAcceleration) > 0f && maxAccel > 1E-08f)
		{
			return math.clamp(math.length(currentAcceleration) / maxAccel, 0f, 1f);
		}
		return 0f;
	}

	private static void ApplyVelocityBraking(ref float3 velocity, float deltaTime, float inFriction, BrakingConfig brakingConfig)
	{
		if (velocity.Equals(float3.zero) || deltaTime < 1E-06f)
		{
			return;
		}
		float num = math.max(0f, brakingConfig.brakingFrictionFactor);
		inFriction = math.max(0f, inFriction * num);
		float num2 = math.max(0f, brakingConfig.brakingDeceleration);
		bool flag = inFriction == 0f;
		bool flag2 = num2 == 0f;
		if (flag & flag2)
		{
			return;
		}
		float3 y = velocity;
		float num3 = deltaTime;
		float num4 = math.clamp(brakingConfig.brakingSubStepTime, 1f / 75f, 0.05f);
		float3 float5 = (flag2 ? float3.zero : ((0f - num2) * math.normalize(velocity)));
		while (num3 >= 1E-06f)
		{
			float num5 = ((num3 > num4 && !flag) ? math.min(num4, num3 * 0.5f) : num3);
			num3 -= num5;
			velocity += ((0f - inFriction) * velocity + float5) * num5;
			if (math.dot(velocity, y) <= 0f)
			{
				velocity = float3.zero;
				return;
			}
		}
		float num6 = math.sqrMagnitude(velocity);
		if (num6 <= 0.0001f || (!flag2 && num6 <= 0.010000001f))
		{
			velocity = float3.zero;
		}
	}

	private static float3 MaintainHorizontalGroundVelocity(bool maintainHorizontalGroundVelocity, float3 Velocity)
	{
		if (Velocity.y != 0f)
		{
			if (maintainHorizontalGroundVelocity)
			{
				return new float3(Velocity.x, 0f, Velocity.z);
			}
			return math.normalize(new float3(Velocity.x, 0f, Velocity.z)) * math.length(Velocity);
		}
		return Velocity;
	}

	public static float GetCurrentFriction(WalkMoveConfig _walkMoveConfig)
	{
		return _walkMoveConfig.groundFriction;
	}

	public static float3 ClampMagnitude(float3 vector, float maxLength)
	{
		if (math.lengthsq(vector) > maxLength * maxLength)
		{
			return math.normalize(vector) * maxLength;
		}
		return vector;
	}
}
