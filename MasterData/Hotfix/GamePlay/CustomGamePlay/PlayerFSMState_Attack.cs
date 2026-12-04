using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal class PlayerFSMState_Attack : PlayerFSMState_Base
{
	private new float timer;

	private float attackStateTime = 0.35f;

	private bool triggerAtkAffact;

	private bool cacheAtk;

	private float banAttackRotateT1;

	private float banAttackRotateT2;

	private float changeSpeedTimer;

	private float changeSpeedT = 0.2f;

	private float enterStateSpeed;

	private float currentMoveSpeed;

	public PlayerFSMState_Attack(Entity entity, World w)
		: base(entity, w)
	{
		compFsm.CustomFSM.AddTransition(new Transition<byte>(2, 4, (Transition<byte> t) => OwnerEntityIsDead()));
		compFsm.CustomFSM.AddTransition(new Transition<byte>(2, 3, (Transition<byte> t) => CanTransition2Skill()));
		compFsm.CustomFSM.AddTransition(new Transition<byte>(2, 1, (Transition<byte> t) => !CanTransition2Attack()));
	}

	public override void OnEnter()
	{
	}

	public override void OnExit()
	{
	}

	public override void OnLogic(float dt)
	{
	}
}
