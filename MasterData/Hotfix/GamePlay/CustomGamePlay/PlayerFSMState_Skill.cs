using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal class PlayerFSMState_Skill : PlayerFSMState_Base
{
	public PlayerFSMState_Skill(Entity entity, World w)
		: base(entity, w)
	{
		compFsm.CustomFSM.AddTransition(new Transition<byte>(3, 4, (Transition<byte> t) => OwnerEntityIsDead()));
		compFsm.CustomFSM.AddTransition(new Transition<byte>(3, 2, (Transition<byte> t) => CanOutSkill() && CanTransition2Attack()));
		compFsm.CustomFSM.AddTransition(new Transition<byte>(3, 1, (Transition<byte> t) => CanOutSkill() && !CanTransition2Attack()));
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	public override void OnExit()
	{
		base.OnExit();
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
	}

	private bool CanOutSkill()
	{
		return true;
	}
}
