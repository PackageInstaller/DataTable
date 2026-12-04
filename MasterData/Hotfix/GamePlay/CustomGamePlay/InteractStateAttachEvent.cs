using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;

namespace CustomGamePlay;

public class InteractStateAttachEvent : GameEvent
{
	public uint CollectorEntityId;

	public uint InteractEntityId;

	public int StateAttachId;

	public int InstanceId;

	public List<int> DropList;

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.InteractStateAttach;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(CollectorEntityId);
		roleStatisDetail.interactStatMap.TryGetValue(StateAttachId, out var value);
		roleStatisDetail.interactStatMap[StateAttachId] = value + 1;
		TrackingUtils.TryMarkBHPvEOpenChest(world, world.GetEntity(roleStatisDetail.PlayerEntityId), InstanceId, StateAttachId, DropList);
		world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3252u, CollectorEntityId, InteractEntityId, StateAttachId);
	}

	public override void Reset()
	{
		CollectorEntityId = 0u;
		InteractEntityId = 0u;
		StateAttachId = 0;
	}
}
