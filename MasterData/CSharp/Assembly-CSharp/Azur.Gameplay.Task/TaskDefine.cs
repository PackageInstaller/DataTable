using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public static class TaskDefine
{
	public static readonly Dictionary<int, Type> taskEnumTaskDic = new Dictionary<int, Type>
	{
		[15700] = typeof(TaskEntityUseItem),
		[14000] = typeof(TaskEntityBagCheckDefault),
		[14100] = typeof(TaskEntityBattleTrigger),
		[14200] = typeof(TaskEntityComplateStory),
		[14300] = typeof(TaskEntityCompleteTask),
		[14400] = typeof(TaskEntityDungeon),
		[14500] = typeof(TaskEntityGuide),
		[14600] = typeof(TaskEntityInterimBattle),
		[15800] = typeof(TaskEntityConditionBase),
		[14700] = typeof(TaskEntityLevel),
		[14800] = typeof(TaskEntityNPCTrigger),
		[14900] = typeof(TaskEntityCondOpenPage),
		[15900] = typeof(TaskEntityPetLevel),
		[15000] = typeof(TaskEntityPhotoScene),
		[15100] = typeof(TaskEntityShopping),
		[15200] = typeof(TaskEntityStoryOpenTask),
		[15300] = typeof(TaskEntitySubChooseItem),
		[15400] = typeof(TaskEntitySubItem),
		[15500] = typeof(TaskEntitySubTypeItem),
		[15600] = typeof(TaskEntityTimeTrigger),
		[15920] = typeof(TaskEntityGuidedAchievements),
		[15940] = typeof(TaskEntityCreatePlayerData),
		[15950] = typeof(TaskEntityActiveNPCTrigger),
		[16300] = typeof(TaskEntityActiveSpecialNPCTrigger),
		[16000] = typeof(TaskEntityEnemiesGroup),
		[16010] = typeof(TaskEntityCheckStatus),
		[16100] = typeof(TaskEntitySignalReceiver),
		[16140] = typeof(TaskEntityPetCheck),
		[16020] = typeof(TaskEntityPlaying),
		[16030] = typeof(TaskEntityLeaveDungeon),
		[16200] = typeof(TaskEntityCompletePlayable),
		[16350] = typeof(TaskEntityAreaTrigger),
		[16400] = typeof(TaskEntityInScene),
		[16500] = typeof(TaskEntityScanCount),
		[16600] = typeof(TaskEntityPackageDownloadComplete),
		[16610] = typeof(TaskEntityPlayableIsFinish),
		[16650] = typeof(TaskEntityPlayableStep),
		[16660] = typeof(TaskEntityWorldUnitVirtualStateCheck),
		[16680] = typeof(TaskEntityCookItem),
		[16690] = typeof(TaskEntityPamiLetter),
		[73900] = typeof(TaskEntityFractalPetCatch),
		[1100] = typeof(TaskEntityActionBase),
		[1200] = typeof(TaskEntityEnvironment),
		[1300] = typeof(TaskEntityCreatItem),
		[1400] = typeof(TaskEntityCreatNPC),
		[1500] = typeof(TaskEntityDeleteItem),
		[1600] = typeof(TaskEntityDeleteNPC),
		[1700] = typeof(TaskEntityKeepActiveNPC),
		[1800] = typeof(TaskEntityKeepAreaMark),
		[1900] = typeof(TaskEntityKeepInactiveNPC),
		[2000] = typeof(TaskEntityKeepPlayTalkPlot),
		[2100] = typeof(TaskEntityOpenPage),
		[2200] = typeof(TaskEntityOpenStory),
		[2300] = typeof(TaskEntityTransferBase),
		[2400] = typeof(TaskEntityTriggerGuide),
		[2410] = typeof(TaskEntityTeamChange),
		[2420] = typeof(TaskEntityTimeLock),
		[2500] = typeof(TaskEntitySetLookAt),
		[2510] = typeof(TaskEntityCommon),
		[2520] = typeof(TaskEntityCommon),
		[2530] = typeof(TaskEntityBlackDialog),
		[2570] = typeof(TaskEntityNarration),
		[2560] = typeof(TaskEntityCommon),
		[3300] = typeof(TaskEntityCommon),
		[2540] = typeof(TaskEntityEquipHero),
		[2550] = typeof(TaskEntityEquipPet),
		[2600] = typeof(TaskEntityChangeTeamMain),
		[2650] = typeof(TaskEntityCommon),
		[2700] = typeof(TaskEntityCommon),
		[2580] = typeof(TaskEntityNpcBubble),
		[2590] = typeof(TaskEntityNpcBubbleList),
		[2800] = typeof(TaskEntityOpenBook),
		[2730] = typeof(TaskEntityActiveBehavior),
		[2740] = typeof(TaskEntityCommon),
		[2750] = typeof(TaskEntityCommon),
		[2900] = typeof(TaskEntityBlack),
		[3000] = typeof(TaskEntityCommon),
		[3100] = typeof(TaskWorldUnitStateChange),
		[3150] = typeof(TaskEntityWorldUnitVirtualState),
		[3200] = typeof(TaskEntityPlayWorldCamera),
		[3330] = typeof(TaskEntityCameraGaze),
		[3310] = typeof(TaskEntityCommon),
		[3320] = typeof(TaskEntityCommon),
		[3400] = typeof(TaskEntityAreaToggle),
		[3450] = typeof(TaskEntityDelay),
		[3460] = typeof(TaskEntityAudioControl),
		[3470] = typeof(TaskEntityCommon),
		[3480] = typeof(TaskEntityCommon),
		[602100] = typeof(TaskEntityOnLookTimelineControl),
		[16370] = typeof(TaskEntityRangeTrigger),
		[3490] = typeof(TaskEntityCommon),
		[3500] = typeof(TaskEntityCommon),
		[3510] = typeof(TaskEntityCommon),
		[3520] = typeof(TaskEntityCommon),
		[3530] = typeof(TaskEntityPlayerRotate),
		[3540] = typeof(TaskEntityPlayEntityAnimation)
	};

	public static readonly Dictionary<int, Type> taskEnumOverriedDic = new Dictionary<int, Type>
	{
		[520400] = typeof(TaskBaseObject),
		[520500] = typeof(TaskNpcObject),
		[520505] = typeof(TaskAirWallObject),
		[520600] = typeof(TaskEnemiesObject),
		[520700] = typeof(TaskPlayableObject)
	};

	public static readonly Dictionary<int, Type> taskEnumControllerDic = new Dictionary<int, Type>
	{
		[530050] = typeof(TaskTimeLockControl),
		[530250] = typeof(TaskTeamChangeControl),
		[530070] = typeof(TaskClearWorldControl),
		[530090] = typeof(TaskDisableTransferControl),
		[530100] = typeof(TaskDisableSystemFunctionControl),
		[530150] = typeof(TaskDisableSystemFunctionByTaskBlockControl),
		[530200] = typeof(TaskDeleteWorldControl),
		[530300] = typeof(TaskKiboTransferController),
		[530350] = typeof(TaskCreateBattleUnitControl),
		[530400] = typeof(TaskNpcBubbleControl),
		[530450] = typeof(TaskNpcBubbleListControl),
		[530500] = typeof(TaskCoverBehaviorGraphControl),
		[530550] = typeof(TaskCreateBattleItemControl),
		[530600] = typeof(TaskWriteBehaviorTreeBlackboardControl),
		[530650] = typeof(TaskForbidHeroControl),
		[530700] = typeof(TaskSwitchEnemyGroupCampControl),
		[530800] = typeof(TaskAreaControl),
		[3480] = typeof(TaskEntityCommon),
		[530850] = typeof(TaskDisablePlayerInputControl),
		[530900] = typeof(TaskLockPlayerGaitControl),
		[530950] = typeof(TaskAdjustCameraParamControl),
		[531000] = typeof(TaskHudVisibleControl)
	};

	public const float DELAYCHECK_TASKTIME = 1f;

	public const int TASKDESCRIPT_BUTTON_DEFAULT = 1;

	public const string ENEMY_DISPLAY_TASK_SLOTS_ASSET_PATH_V2 = "Config/World/EnemiesConfig/DisplaySlotsTask/{0}";

	public const int TASKDATA_TEMPNODE_NODEID_NUMBER = 838860;

	public const int TASKDATA_TEMPENTITY_INDEXID_NUMBER = 254;

	public const int TASKINTERACT_INPUTTYPE_TASKSUBITEM = 14;

	public const int TASKINTERACT_INPUTTYPE_TASKACTIVESTORY = 15;

	public const int TASKINTERACT_INPUTTYPE_TASKEMPTY = 13;

	public const int TASKINTERACT_INPUTTYPE_TASKSTART = 12;

	public const int TASKINTERACT_INPUTTYPE_TASKPHOTO = 36;

	public const int TASK_NPCDELETE_LENGTH = 30;

	public const int TASK_GUIDE_TYPE_PINT = 1004;
}
