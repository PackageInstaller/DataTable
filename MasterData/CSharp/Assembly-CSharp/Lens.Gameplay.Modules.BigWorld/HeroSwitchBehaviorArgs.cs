using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroSwitchBehaviorArgs : FluentBehaviorArgs
{
	public Vector3 position;

	public new Vector3 direction;

	public EntityHandle lastHero;

	public EntityHandle nextHero;

	public Vector3 offset;

	public bool isNotShowEnterEffect;

	public bool isGrounded;

	public bool isSwitcHerohEnter = true;

	public bool isSvrSync;

	public bool hasTarget;

	public bool isNotMove;

	public bool freezeEnterSkill;

	public EVehicleSilentMode vehicleSilentMode;

	public override void OnReset()
	{
		isNotShowEnterEffect = false;
		isGrounded = true;
		isSwitcHerohEnter = true;
		hasTarget = false;
		isNotMove = false;
		freezeEnterSkill = false;
		vehicleSilentMode = EVehicleSilentMode.Auto;
	}
}
