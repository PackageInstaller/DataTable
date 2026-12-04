using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameOpenThirdBoxEvent : GameEvent
{
	public bool IsThirdBox;

	public int BeforeEventCurrency;

	public uint GroupId { get; set; }

	public uint PlayerEntityId { get; set; }

	public int BoxId { get; set; }

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.OpenThreeBox;
	}

	public override void Reset()
	{
		GroupId = 0u;
		IsThirdBox = false;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		Entity entity = world.GetEntity(PlayerEntityId);
		TrackingUtils.AddTrakingEvent_OpenBox(world, gameStaticsDetailComp, entity, BoxId, BeforeEventCurrency);
		if (!IsThirdBox)
		{
			return;
		}
		TeamStatisDetail teamStatisDetail = gameStaticsDetailComp.TryGetTeamStatisDetail(GroupId);
		if (teamStatisDetail != null)
		{
			teamStatisDetail.StatisList[4]++;
		}
		if (GameModeUtils.IsARAMorARAMRankMode(world))
		{
			ARAMGameModeComponent singletonComponent = world.GetSingletonComponent<ARAMGameModeComponent>();
			uint num = GroupId - 1;
			if (num >= 0 && num < singletonComponent.TeamStatisDatas.Count)
			{
				ARAMTeamStatisData value = singletonComponent.TeamStatisDatas.get_Item((int)num);
				value.OpenThreeBox++;
				singletonComponent.TeamStatisDatas.set_Item((int)num, value);
				world.GetSingletonEntity().ModifyComponent<ARAMGameModeComponent>(1);
			}
		}
	}
}
