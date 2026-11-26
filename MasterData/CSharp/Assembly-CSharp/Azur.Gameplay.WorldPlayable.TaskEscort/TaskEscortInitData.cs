using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable.TaskEscort;

public class TaskEscortInitData
{
	public float playableUpdateInterval;

	public string targetTag;

	public int trackIconId;

	public int interactId;

	public string interactButtonText;

	public bool needBeforeEscortPerformance;

	public EWorldObjectStateType completeStateType;

	public List<CheckpointData> checkpointDatas;

	public Action OnInteractStartTask;

	public Action OnBeforeEscortPerformanceBegin;

	public Action<int> OnCheckpointPerformanceBegin;

	public Action OnOutOnFinishTask;
}
