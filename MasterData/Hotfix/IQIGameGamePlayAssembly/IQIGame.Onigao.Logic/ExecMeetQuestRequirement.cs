using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecMeetQuestRequirement : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamMeetQuestRequirement execParamMeetQuestRequirement = _config as ExecParamMeetQuestRequirement;
		if (execParamMeetQuestRequirement.questCid <= 0)
		{
			LogicLog.LogError($"任务cid配置错误：{execParamMeetQuestRequirement.questCid}");
			return;
		}
		if (player == null)
		{
			player = region.level.leaderPlayer;
			LogicLog.LogWarning($"完成任务目标的执行（任务：{execParamMeetQuestRequirement.questCid}）不是由玩家触发的，已将对应的玩家指定为关卡队长。");
		}
		LogicPlayer logicPlayer = player.logicPlayer;
		if (logicPlayer.currentQuests.TryGetValue(execParamMeetQuestRequirement.questCid, out var value))
		{
			LogicQuestModule.Instance.SetFinished(logicPlayer, value);
		}
		else
		{
			LogicLog.LogWarning($"玩家已接取的任务中找不到配置的任务id：{execParamMeetQuestRequirement.questCid}。");
		}
	}
}
