using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public struct TaskInfoData
{
	public int taskId;

	public int nodeId;

	public int index;

	public long conditionInfoId;

	public int nowValue;

	public int maxValue;

	public bool isComplate;

	public bool isHasSpecial;

	public int specialGuidId;

	public bool hasNpc;

	public bool canTraceNpc;

	public float npcShowTime;

	public float npcHideTime;

	public int sceneId;

	public bool isUnneed;

	public bool hideOptional;

	public bool hasTime;

	public int startTime;

	public int endTime;

	public bool isJumpDay;

	public bool mergeTarget;

	public int mergeTargetFinish;

	public int mergeTargetCount;

	public List<bool> mergedCompleteIndex;

	public List<TaskMapTriggerData> mergedMapDatas;
}
