using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class CfgQuestExtends
{
	public static QuestProcessMode GetProcessMode(this CfgQuest self)
	{
		if (CfgQuestCache.GetParent(self.Id) > 0 && self.ChildQuests.Count == 0)
		{
			LogGame.LogError("只支持主任务，当前任务是子任务");
			return QuestProcessMode.Error;
		}
		if (self.ChildQuests.Count == 0)
		{
			return QuestProcessMode.Single;
		}
		switch (self.TargetType)
		{
		case QuestTargetType.None:
			return QuestProcessMode.Error;
		case QuestTargetType.Sequence:
		case QuestTargetType.Selector:
		case QuestTargetType.Switch:
		case QuestTargetType.Repeat:
			return QuestProcessMode.Serial;
		case QuestTargetType.JoinAll:
		case QuestTargetType.JoinAny:
		case QuestTargetType.JoinMany:
			return QuestProcessMode.Parallel;
		default:
			return QuestProcessMode.Single;
		}
	}
}
