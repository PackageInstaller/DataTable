using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
[ProtoInclude(14300, typeof(TaskCondCompleteTaskData))]
[ProtoInclude(14000, typeof(TaskCondBagCheckDefaultData))]
[ProtoInclude(14100, typeof(TaskCondBattleTriggerData))]
[ProtoInclude(14200, typeof(TaskCondComplateStoryData))]
[ProtoInclude(14400, typeof(TaskCondDungeonData))]
[ProtoInclude(14500, typeof(TaskCondGuideData))]
[ProtoInclude(14600, typeof(TaskCondInterimBattleData))]
[ProtoInclude(14700, typeof(TaskCondLevelData))]
[ProtoInclude(14800, typeof(TaskCondNPCTriggerData))]
[ProtoInclude(14900, typeof(TaskCondOpenPageData))]
[ProtoInclude(15000, typeof(TaskCondPhotoSceneData))]
[ProtoInclude(15100, typeof(TaskCondShoppingData))]
[ProtoInclude(15200, typeof(TaskCondStoryOpenTaskData))]
[ProtoInclude(15300, typeof(TaskCondSubChooseItemData))]
[ProtoInclude(15400, typeof(TaskCondSubItemData))]
[ProtoInclude(15500, typeof(TaskCondSubTypeItemData))]
[ProtoInclude(15600, typeof(TaskCondTimeTriggerData))]
[ProtoInclude(15700, typeof(TaskCondUseItemData))]
[ProtoInclude(15900, typeof(TaskCondPetLevelData))]
[ProtoInclude(15920, typeof(TaskCondGuidedAchievementsData))]
[ProtoInclude(15940, typeof(TaskCondCreatPlayerData))]
[ProtoInclude(15950, typeof(TaskCondActiveNPCTriggerData))]
[ProtoInclude(16300, typeof(TaskCondActiveSpecialNPCTriggerData))]
[ProtoInclude(16000, typeof(TaskCondEnemiesGroupData))]
[ProtoInclude(16010, typeof(TaskCondEntityStatusData))]
[ProtoInclude(16100, typeof(TaskCondSignalReceiverData))]
[ProtoInclude(16140, typeof(TaskCondPetCheckData))]
[ProtoInclude(16020, typeof(TaskCondPlayingData))]
[ProtoInclude(16030, typeof(TaskCondLeaveDungeonData))]
[ProtoInclude(16200, typeof(TaskCondCompletePlayableData))]
[ProtoInclude(73900, typeof(TaskCondFractalPetCatchData))]
[ProtoInclude(16350, typeof(TaskCondAreaTriggerData))]
[ProtoInclude(16370, typeof(TaskCondRangeTriggerData))]
[ProtoInclude(16400, typeof(TaskCondInSceneData))]
[ProtoInclude(16500, typeof(TaskCondScanCountData))]
[ProtoInclude(16600, typeof(TaskCondPackageDownloadCompleteData))]
[ProtoInclude(16610, typeof(TaskCondPlayableIsFinishData))]
[ProtoInclude(16650, typeof(TaskCondPlayableStepData))]
[ProtoInclude(16660, typeof(TaskCondWorldUnitVirtualStateData))]
[ProtoInclude(16670, typeof(TaskCondCompleteTaskStepData))]
[ProtoInclude(16680, typeof(TaskCondCookItemData))]
[ProtoInclude(16690, typeof(TaskCondPamiLetterData))]
public class TaskConditionBaseData : TaskContentBaseData
{
	[ProtoMember(15801)]
	public int dataType { get; set; }

	[ProtoMember(15802)]
	public TaskMapTriggerData mapData { get; set; }

	[ProtoMember(15803)]
	public long conditionInfoId { get; set; }

	[ProtoMember(15804)]
	public bool unneedCompleted { get; set; }

	[ProtoMember(15805)]
	public bool hideOptional { get; set; }

	[ProtoMember(15806)]
	public bool useMultiData { get; set; }

	[ProtoMember(15807)]
	public List<TaskMapTriggerData> mapDatas { get; set; }

	[ProtoMember(15808)]
	public bool mergeTarget { get; set; }
}
