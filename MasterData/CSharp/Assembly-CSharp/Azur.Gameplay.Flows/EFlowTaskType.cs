namespace Azur.Gameplay.Flows;

public enum EFlowTaskType
{
	ClearScene = 1,
	LoadScene = 2,
	UnloadAsset = 3,
	ClearPlayer = 4,
	LoadPlayer = 5,
	PrepareProxy = 6,
	WorldAOI = 7,
	LoadHome = 8,
	WorldAOIUpdate = 9,
	TransPlayerStart = 10,
	TransPlayerEnd = 11,
	TransferScene = 12,
	KiboDuelPreload = 13,
	PlayStoryStart = 14,
	UnloadPreviousWorldMapTable = 15,
	InitGameMgrs = 16,
	KiboDuelLoadPlayer = 17,
	ClientReady = 18,
	ReloadScene = 19,
	TryCreatePlayer = 20,
	ClearOtherPlayer = 21,
	MultiPlayerCityChangeReady = 22,
	WorldAOIForce = 23,
	WaitEnemyGroupData = 31,
	LevelSimulatorCache = 89,
	PurifyLoadPlayer = 90,
	AssetCheck = 99
}
