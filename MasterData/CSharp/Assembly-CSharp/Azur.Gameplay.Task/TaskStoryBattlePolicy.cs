namespace Azur.Gameplay.Task;

public static class TaskStoryBattlePolicy
{
	public static bool IsPlayerControlStoryType(int storyType)
	{
		if (storyType != 0)
		{
			return storyType == 3;
		}
		return true;
	}

	public static TaskStoryBattleDecision Evaluate(TaskStoryBattleFacts facts)
	{
		if (!facts.IsInBattle)
		{
			return new TaskStoryBattleDecision(ETaskStoryBattleAction.PassThrough, ETaskStoryBattleDecisionReason.NotInBattle);
		}
		if (!facts.TriggerTaskConfigValid)
		{
			return new TaskStoryBattleDecision(ETaskStoryBattleAction.Block, ETaskStoryBattleDecisionReason.InvalidTriggerTask);
		}
		return new TaskStoryBattleDecision(ETaskStoryBattleAction.AllowAndBreakBattle, ETaskStoryBattleDecisionReason.BattleStoryAllowed);
	}
}
