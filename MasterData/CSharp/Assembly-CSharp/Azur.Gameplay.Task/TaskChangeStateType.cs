namespace Azur.Gameplay.Task;

public enum TaskChangeStateType
{
	None,
	TaskTraceStart,
	TaskTraceChange,
	TaskTraceEnd,
	TaskNodeStart,
	TaskNodeChange,
	TaskNodeEnd,
	TaskTargetChange,
	TaskOnlyRfresh,
	TaskDefaultPlay,
	NewTask
}
