using CSnap.Core;

namespace CustomGamePlay;

public class GameBDEvent : GameEvent
{
	public uint BDConfigId;

	public uint CarrierEntityId;

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.BD;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		if (((EntityIdentity)CarrierEntityId).EntityType == 12)
		{
			uint playerEntityIdByRoleId = GamePlayStaticUtils.GetPlayerEntityIdByRoleId(world, CarrierEntityId);
			if (playerEntityIdByRoleId != 0)
			{
				gameStaticsDetailComp.TryGetPlayerStatisDetail(playerEntityIdByRoleId)?.GetDamageRaiseData(world, BDConfigId);
			}
		}
	}

	public override void Reset()
	{
		BDConfigId = 0u;
	}
}
