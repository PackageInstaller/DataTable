namespace Azur.Gameplay.Task;

public interface ITaskStoryRangeEntryValidator
{
	bool IsAutomaticRangeTrigger { get; }

	bool IsPlayerInStoryTriggerRange();
}
