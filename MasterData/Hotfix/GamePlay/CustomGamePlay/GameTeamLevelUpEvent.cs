using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameTeamLevelUpEvent : GameEvent
{
	public uint PlayerEntityId;

	public int beforeExp;

	public int afterExp;

	public string BeforeLevelData;

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.TeamLevelUp;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		Entity entity = world.GetEntity(PlayerEntityId);
		if (entity != null)
		{
			if (GameModeUtils.IsPVEMode(world))
			{
				TrackingUtils.TryMarkBHPvELevelUp(world, entity, BeforeLevelData);
			}
			else
			{
				TrackingUtils.AddTrakingEvent_LevelUp(world, gameStaticsDetailComp, entity, beforeExp, afterExp, PawnUtil.GetEntityCurCurrencyNum(world, entity.ID));
			}
		}
	}

	public override void Reset()
	{
		PlayerEntityId = 0u;
	}
}
