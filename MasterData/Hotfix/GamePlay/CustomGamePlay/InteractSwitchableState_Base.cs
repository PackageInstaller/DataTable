using System;
using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

public abstract class InteractSwitchableState_Base : State<byte>
{
	protected World attachedWorld;

	protected Entity attachedEntity;

	protected FSMComponent compFsm;

	protected CombatActorInteract attachedCombatActorInteract;

	protected Entity OwnerEntity => attachedCombatActorInteract.AttachedEntity;

	protected InteractSwitchableState_Base(CombatActorInteract combatActorInteract, World world)
		: base((Action<State<byte, string>>)null, (Action<State<byte, string>>)null, (Action<State<byte, string>>)null, (Func<State<byte, string>, bool>)null, false, false)
	{
		attachedCombatActorInteract = combatActorInteract;
		attachedWorld = world;
		attachedEntity = attachedCombatActorInteract.AttachedEntity;
		compFsm = attachedEntity.GetComponent<FSMComponent, Game>();
		SetFSMTransition();
	}

	protected virtual void SetFSMTransition()
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
	}
}
