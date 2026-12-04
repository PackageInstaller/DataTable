using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public class GameSwitchPOIEvent : GameEvent
{
	public int mapID { get; set; }

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.SwitchPOI;
	}

	public override void Reset()
	{
		mapID = 0;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		SceneGameModeConfig sceneGameModeConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameModesConfig.Get(mapID);
		if (sceneGameModeConfig != null && sceneGameModeConfig.BossFlag)
		{
			world.GetSingletonComponent<GameStateComponent>().MarkBossStartTimestamps(world);
		}
	}
}
