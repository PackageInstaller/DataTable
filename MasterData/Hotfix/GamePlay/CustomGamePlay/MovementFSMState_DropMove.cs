using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class MovementFSMState_DropMove : MovementFSMState_Base
{
	private DropMoveConfig _dropMoveConfig;

	private bool _isDroped;

	private float dropTime;

	public MovementFSMState_DropMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransitionFromAny(new Transition<byte>(0, 9, (Transition<byte> t) => OwnerEntityIsDrop()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(9, 0, (Transition<byte> t) => OwnerEntityIsGrounded()));
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		_dropMoveConfig = MovementConfigBase as DropMoveConfig;
	}

	protected override void OnEnterState()
	{
		_isDroped = false;
		needsExitTime = true;
	}

	protected override void OnExecute(float dt)
	{
		if (!_isDroped)
		{
			StartDrop();
		}
		else
		{
			CheckTransition();
		}
	}

	private void StartDrop()
	{
		quaternion q = quaternion.RotateY(RandomUtil.worldRandomFloat(-180f, 180f));
		float num = RandomUtil.worldRandomFloat(_dropMoveConfig.dropVerticalRange.x, _dropMoveConfig.dropVerticalRange.y);
		float num2 = RandomUtil.worldRandomFloat(_dropMoveConfig.dropHorizontalRange.x, _dropMoveConfig.dropHorizontalRange.y);
		float3 gravity = GetGravity();
		float num3 = math.sqrt(gravity.y * num);
		dropTime = num3 / gravity.y * 2f;
		float num4 = num2 / dropTime;
		float3 float5 = math.mul(q, float3.forward) * num4;
		float3 newVelocity = new float3(float5.x, num3, float5.z);
		ApplyVelocityToVelocityComponent(newVelocity);
		_isDroped = true;
	}

	protected bool OwnerEntityIsDrop()
	{
		if (PawnUtil.IsRolePawn(PawnEntity))
		{
			PawnEntity.GetComponent<SpecialMoveComponent, Game>();
		}
		return false;
	}

	private bool CheckTransition()
	{
		int num;
		if (passedTime >= dropTime)
		{
			num = (_isDroped ? 1 : 0);
			if (num != 0)
			{
				goto IL_0022;
			}
		}
		else
		{
			num = 0;
		}
		if (OwnerEntityIsGrounded())
		{
			goto IL_0022;
		}
		goto IL_002d;
		IL_002d:
		return (byte)num != 0;
		IL_0022:
		fsm.StateCanExit();
		goto IL_002d;
	}
}
