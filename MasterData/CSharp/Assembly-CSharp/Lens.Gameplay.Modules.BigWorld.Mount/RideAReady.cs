using Lens.Gameplay.Modules.BigWorld.Common;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class RideAReady : BaseState
{
	private bool cannotLeave;

	public override void OnUpdate()
	{
	}

	public override void OnFixedUpdate()
	{
	}

	public override void LateFixedUpdate()
	{
	}

	public override void Move(bool addVelocity = false)
	{
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override bool CanLeave(long toStateId)
	{
		return !cannotLeave;
	}

	protected override void EnterDefaultPose()
	{
		cannotLeave = true;
		blackBoard.gravityvelocity = Vector3.zero;
	}

	public override void Leave(long toStateId)
	{
		cannotLeave = false;
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		cannotLeave = false;
		base.OnReset();
	}

	protected override void HandlePlayerInput_localControlled()
	{
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
	}
}
