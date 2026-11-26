namespace Azur.Gameplay.Task;

public readonly struct TaskStoryBattleFacts
{
	public bool IsInBattle { get; }

	public bool TriggerTaskConfigValid { get; }

	public int TriggerTaskType { get; }

	public int MainTaskBattleOwnerTaskId { get; }

	public bool IsMainTaskStoryPriorityGateActive { get; }

	public TaskStoryBattleFacts(bool isInBattle, bool triggerTaskConfigValid, int triggerTaskType = 0, int mainTaskBattleOwnerTaskId = 0, bool isMainTaskStoryPriorityGateActive = false)
	{
		IsInBattle = isInBattle;
		TriggerTaskConfigValid = triggerTaskConfigValid;
		TriggerTaskType = triggerTaskType;
		MainTaskBattleOwnerTaskId = mainTaskBattleOwnerTaskId;
		IsMainTaskStoryPriorityGateActive = isMainTaskStoryPriorityGateActive;
	}
}
