namespace Azur.Gameplay.Task;

public readonly struct TaskStoryBattleDecision
{
	public ETaskStoryBattleAction Action { get; }

	public ETaskStoryBattleDecisionReason Reason { get; }

	internal TaskStoryBattleDecision(ETaskStoryBattleAction action, ETaskStoryBattleDecisionReason reason)
	{
		Action = action;
		Reason = reason;
	}
}
