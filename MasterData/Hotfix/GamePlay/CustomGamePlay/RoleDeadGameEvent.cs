using CSnap.Core;

namespace CustomGamePlay;

public class RoleDeadGameEvent : GameEvent
{
	public uint KillerEntityId;

	public uint DeadEntityId;

	public EntityDeathType DeathType;

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.Die;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
	}

	public override void Reset()
	{
		KillerEntityId = 0u;
		DeadEntityId = 0u;
		DeathType = (EntityDeathType)0;
	}
}
