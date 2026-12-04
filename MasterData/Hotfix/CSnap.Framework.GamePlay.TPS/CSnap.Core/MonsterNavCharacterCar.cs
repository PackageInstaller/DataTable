using CSnap.Math;
using CustomGamePlay;
using Entitas;
using cfg.common;

namespace CSnap.Core;

public class MonsterNavCharacterCar : MonsterNavCharacterKCC
{
	public bool NeedMoving;

	public float3 Destination;

	public float Speed;

	public MonsterNavCharacterCar(World world, Entity ownerEntity, IKccAgent kccAgent)
		: base(world, ownerEntity, kccAgent)
	{
		navAgent.enabled = false;
		NeedMoving = false;
		Speed = 0f;
		Destination = float3.zero;
	}

	public override bool StopMovement()
	{
		NeedMoving = false;
		return true;
	}

	public override void SetSpeed(float newSpeed)
	{
		float num = 1f + GamePlayStaticUtils.GetFinalPropertyValue(World, OwnerEntity.ID, EPropertyEnum.MoveSpeedRate);
		Speed = newSpeed * num;
	}

	protected override bool IsTouchGround()
	{
		if (KCCMotor == null)
		{
			return false;
		}
		return KCCMotor.GroundingStatus.IsStableOnGround;
	}

	public override bool MoveToDestination(float3 destination, int status)
	{
		NeedMoving = true;
		Destination = destination;
		return true;
	}

	public override float3 GetDesiredVelocity()
	{
		if (!NeedMoving)
		{
			return float3.zero;
		}
		if (Destination.Equals(float3.zero))
		{
			return float3.zero;
		}
		MonsterInfoComponent component = OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
		if (component == null || !component.HasInitialized)
		{
			return float3.zero;
		}
		float3 logicPosition = OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		logicPosition.y -= component.TypeInfo.PrefabYOffset;
		if (math.length(Destination - logicPosition) < 0.05f)
		{
			return float3.zero;
		}
		return math.normalize(Destination - logicPosition) * Speed;
	}
}
