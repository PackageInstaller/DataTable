using CSnap.Core;

namespace CustomGamePlay;

public class GameSoldierLevelEvent : GameEvent
{
	public uint GroupId { get; set; }

	public uint soldierLevel { get; set; }

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.SoldierLevel;
	}

	public override void Reset()
	{
		GroupId = 0u;
		soldierLevel = 1u;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		TeamStatisDetail teamStatisDetail = gameStaticsDetailComp.TryGetTeamStatisDetail(GroupId);
		if (teamStatisDetail != null)
		{
			teamStatisDetail.StatisList[3] = soldierLevel;
		}
		if (GameModeUtils.IsARAMorARAMRankMode(world))
		{
			ARAMGameModeComponent singletonComponent = world.GetSingletonComponent<ARAMGameModeComponent>();
			uint num = GroupId - 1;
			if (num >= 0 && num < singletonComponent.TeamStatisDatas.Count)
			{
				ARAMTeamStatisData value = singletonComponent.TeamStatisDatas.get_Item((int)num);
				value.SoldierLevel = soldierLevel;
				singletonComponent.TeamStatisDatas.set_Item((int)num, value);
				world.GetSingletonEntity().ModifyComponent<ARAMGameModeComponent>(1);
			}
		}
	}
}
