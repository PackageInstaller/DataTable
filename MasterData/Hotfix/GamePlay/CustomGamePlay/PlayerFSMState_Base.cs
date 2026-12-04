using System;
using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal abstract class PlayerFSMState_Base : State<byte>
{
	protected World world;

	protected Entity playerEntity;

	protected FSMComponent compFsm;

	protected ICharacterControllerProxy characterControllerProxy;

	private CombatActorRole _combatActorPlayer;

	protected ICharacterControllerProxy CharacterControllerProxy
	{
		get
		{
			if (characterControllerProxy == null)
			{
				characterControllerProxy = playerEntity.GetEntityActor<IEntityActor>() as ICharacterControllerProxy;
			}
			return characterControllerProxy;
		}
		set
		{
			characterControllerProxy = value;
		}
	}

	protected CombatActorRole combatActorPlayer
	{
		get
		{
			if (_combatActorPlayer == null)
			{
				_combatActorPlayer = playerEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor as CombatActorRole;
			}
			return _combatActorPlayer;
		}
	}

	protected PlayerFSMState_Base(Entity entity, World w)
		: base((Action<State<byte, string>>)null, (Action<State<byte, string>>)null, (Action<State<byte, string>>)null, (Func<State<byte, string>, bool>)null, false, false)
	{
		world = w;
		playerEntity = entity;
		compFsm = entity.GetComponent<FSMComponent, Game>();
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (CharacterControllerProxy == null)
		{
			CharacterControllerProxy = playerEntity.GetEntityActor<IEntityActor>() as ICharacterControllerProxy;
		}
	}

	protected virtual bool CanTransition2Skill()
	{
		if (OwnerEntityIsDead())
		{
			return false;
		}
		return false;
	}

	protected virtual bool CanTransition2Attack()
	{
		if (OwnerEntityIsDead())
		{
			return false;
		}
		return false;
	}

	protected virtual bool OwnerEntityIsDead()
	{
		return playerEntity.HasTag(17);
	}

	public override void OnUpdate(float dt)
	{
	}
}
