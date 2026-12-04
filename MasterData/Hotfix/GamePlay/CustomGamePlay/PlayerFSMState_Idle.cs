using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal class PlayerFSMState_Idle : PlayerFSMState_Base
{
	public PlayerFSMState_Idle(Entity entity, World w)
		: base(entity, w)
	{
		compFsm.CustomFSM.AddTransition(new Transition<byte>(1, 4, (Transition<byte> t) => OwnerEntityIsDead()));
		compFsm.CustomFSM.AddTransition(new Transition<byte>(1, 3, (Transition<byte> t) => CanTransition2Skill()));
		compFsm.CustomFSM.AddTransition(new Transition<byte>(1, 2, (Transition<byte> t) => CanTransition2Attack()));
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	public override void OnLogic(float dt)
	{
	}

	public override void OnExit()
	{
		base.OnExit();
	}

	public override void OnUpdate(float dt)
	{
		base.OnUpdate(dt);
		if (world.IsRunningClient())
		{
			PlayIdleStateAnimation();
		}
	}

	protected void PlayIdleStateAnimation()
	{
		playerEntity.GetComponent<VelocityComponent, Game>();
		PlayerInputComponent playerInputComponent = PawnUtil.GetPlayerEntityByRoleEntity(world, playerEntity)?.GetComponent<PlayerInputComponent, Game>();
		float x = playerInputComponent.InputAxisMove.x;
		float y = playerInputComponent.InputAxisMove.y;
		if (!(x > 0f))
		{
			_ = 0f;
		}
		if (!(y > 0f))
		{
			_ = 0f;
		}
	}
}
