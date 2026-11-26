namespace Azur.Gameplay.GameEvent;

public enum EWorldObjectEvent
{
	DefaultEntityCreated,
	DefaultEntityDeleted,
	OnGroupMonsterCreated,
	ServerDataSync,
	WorldEnemyGroupStateChange,
	WorldEnemyGroupStartFight,
	MonsterSceneStateChange,
	WorldPlayableCreate,
	WorldUnitActiveStateChange,
	MonsterInEnterBattleRangeChange,
	WorldUnitGameObjectChange,
	WorldBreakableReady,
	WorldNpcUnitCreate,
	WorldNpcEntityCreated,
	WorldUnitCreate,
	ServerWorldUnitAppear,
	EMPActionEntityPreloadStart,
	EMPActionEntityPreloadFinish,
	ServerDynamicObjDel,
	WorldObjectPreloadUnhide
}
