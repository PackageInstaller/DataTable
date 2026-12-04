using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal class PlayerFSMState_Dead : PlayerFSMState_Base
{
	public PlayerFSMState_Dead(Entity entity, World w)
		: base(entity, w)
	{
		compFsm.CustomFSM.AddTransition(new Transition<byte>(4, 1, (Transition<byte> t) => !OwnerEntityIsDead()));
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (world.IsRunningClient())
		{
			PlayIdleStateAnimation();
		}
	}

	protected void PlayIdleStateAnimation()
	{
	}
}
