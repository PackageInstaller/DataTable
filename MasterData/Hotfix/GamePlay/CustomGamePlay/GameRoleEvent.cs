using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameRoleEvent : GameEvent
{
	public bool isChangeRoleEvent;

	public float CurrentChangeRoleTime;

	private float LastChangeRoleTime;

	public bool isRoleDeadEvent;

	public float RoleDeadTime;

	public bool isRoleRespawnEvent;

	public float RoleRespawnTime;

	public bool isRoleMoveEvent;

	public float CurrentRoleDistanceMoved;

	public uint NewEntityId { get; set; }

	public uint OldEntityId { get; set; }

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.Role;
	}

	public override void Reset()
	{
		NewEntityId = 0u;
		OldEntityId = 0u;
		isChangeRoleEvent = false;
		isRoleDeadEvent = false;
		isRoleRespawnEvent = false;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		if (isRoleMoveEvent)
		{
			Entity entity = world.GetEntity(OldEntityId);
			if (entity != null && RoleUtil.IsRoleShowVisual(entity))
			{
				gameStaticsDetailComp.TryGetRoleStatisDetail(OldEntityId).RoleTotalDistanceMoved = CurrentRoleDistanceMoved;
			}
		}
	}
}
