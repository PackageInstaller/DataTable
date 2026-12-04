using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecAcceptQuest : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamAcceptQuest execParamAcceptQuest = _config as ExecParamAcceptQuest;
		if (execParamAcceptQuest.questCid <= 0)
		{
			LogicLog.LogError($"任务id非法：{execParamAcceptQuest.questCid}");
		}
		else if (!LogicQuestModule.Instance.AcceptQuest(player.logicPlayer, execParamAcceptQuest.questCid))
		{
			LogicLog.LogError($"接取任务执行失败：{execParamAcceptQuest.questCid}");
		}
	}
}
