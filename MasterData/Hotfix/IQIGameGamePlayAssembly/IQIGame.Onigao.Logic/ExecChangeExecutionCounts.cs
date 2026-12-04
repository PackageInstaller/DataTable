using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public class ExecChangeExecutionCounts : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeExecutionCounts execParamChangeExecutionCounts = _config as ExecParamChangeExecutionCounts;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (!LgLevelEntityUtil.GetEntitiesByDynCfgKeys(region, triggerEntity, execParamChangeExecutionCounts.tagOrMcid, list))
		{
			ListPool<LevelEntity>.Put(list);
			LogicLog.LogError(string.Format("根据配置未找到任何实体。 Region = {0}, service: {1}, 执行: 改变实体执行次数。triggerEntity is null? {2}, tagOrMcid：{3}", region.CfgRegionInstance.Id, serviceCid, triggerEntity == null, (execParamChangeExecutionCounts.tagOrMcid != null && execParamChangeExecutionCounts.tagOrMcid.Count > 0) ? string.Join(',', execParamChangeExecutionCounts.tagOrMcid) : "空"));
			return;
		}
		int type = execParamChangeExecutionCounts.type;
		int value = execParamChangeExecutionCounts.value;
		foreach (LevelEntity item in list)
		{
			switch (type)
			{
			case 0:
				item.execCount = value;
				break;
			case 1:
				item.execCount += value;
				break;
			}
		}
		region.UpdateEntities(player, list, LevelEntityShowHideAction.None, stopMoveAndSyncPos: false);
		ListPool<LevelEntity>.Put(list);
	}
}
