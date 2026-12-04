namespace CustomGamePlay.MessageService;

public enum FlowEvent
{
	FlowEvents = 6000,
	Flow_Level_TriggerChangeLevelState = 6001,
	Flow_Level_LevelStateChanged = 6002,
	Flow_Level_OnPortalTrigger = 6005,
	Flow_Level_EventActive = 6007,
	Flow_Level_Signal = 6014,
	Flow_Tips_Common_Index = 6101,
	Flow_Team_ScoreChange = 6201,
	Flow_Level_Settlement = 6501,
	Flow_Level_EliteMonsterSpawn = 6503,
	Flow_Level_PortalCreate = 6504,
	Flow_Level_PortalRemove = 6505,
	Flow_Level_BossStageArrive_Server = 6506,
	Flow_Level_BossStageArrive_Client = 6507,
	Flow_Level_POIFinished = 6508,
	Flow_Level_MonsterLineLevelUp = 6509,
	Flow_Level_CreateInteract = 6510,
	Flow_Level_DoStateAttachAction = 6511,
	Flow_Level_PreRemoveInteract = 6512,
	Flow_Level_RemoveInteract = 6513,
	Flow_LevelMission_StateChange = 6801,
	Flow_Mission_ListenAIBorn = 6802,
	Flow_Listen_AIDataRemove = 6803,
	Flow_LevelMission_ProgressChange = 6804,
	Flow_LevelMission_EventAISpawnFinish = 6805,
	Flow_Guide_BootStart = 10001
}
