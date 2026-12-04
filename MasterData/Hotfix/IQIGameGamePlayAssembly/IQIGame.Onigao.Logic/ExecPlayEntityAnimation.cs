using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecPlayEntityAnimation : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamPlayEntityAnimation execParamPlayEntityAnimation = _config as ExecParamPlayEntityAnimation;
		List<LevelEntity> list = new List<LevelEntity>();
		if (!LgLevelEntityUtil.GetEntitiesByDynCfgKeys(region, triggerEntity, execParamPlayEntityAnimation.tagOrMcid, list))
		{
			LogicLog.LogError(string.Format("根据配置未找到任何实体。 Region = {0}, service: {1}, 执行: 改变实体动画。triggerEntity is null? {2}, tagOrMcid：{3}", region.CfgRegionInstance.Id, serviceCid, triggerEntity == null, (execParamPlayEntityAnimation.tagOrMcid != null && execParamPlayEntityAnimation.tagOrMcid.Count > 0) ? string.Join(',', execParamPlayEntityAnimation.tagOrMcid) : "空"));
			return;
		}
		if (!execParamPlayEntityAnimation.isOneTime)
		{
			int num = execParamPlayEntityAnimation.actionID;
			if (num != 0)
			{
				num = TableCenter.entityAnimAction.Get(execParamPlayEntityAnimation.actionID).GetActualSaveId();
			}
			foreach (LevelEntity item in list)
			{
				item.curAnimationCid = num;
			}
		}
		region.NotifyPlayEntityAnimAction(player, list, execParamPlayEntityAnimation.actionID, execParamPlayEntityAnimation.isOneTime);
	}
}
