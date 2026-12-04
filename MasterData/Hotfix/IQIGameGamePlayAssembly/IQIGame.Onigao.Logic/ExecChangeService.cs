using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecChangeService : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeService execParamChangeService = _config as ExecParamChangeService;
		if (!execParamChangeService.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		if (actualValue == 0)
		{
			if (triggerEntity != null)
			{
				region.level.delayServiceMgr.CancelDelayByEntity(triggerEntity.id);
				triggerEntity.serviceMgr.Refresh(execParamChangeService.services);
			}
			else
			{
				LogicLog.LogError($"region={region.CfgRegionInstance.Id}, 根据TagOrMcid[{actualValue}]找不到任何实体。");
			}
			return;
		}
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		region.GetEntitiesByTagOrMcid(actualValue, list, includeInactive: true);
		if (list.Count > 0)
		{
			foreach (LevelEntity item in list)
			{
				item.serviceMgr.Refresh(execParamChangeService.services);
				region.level.delayServiceMgr.CancelDelayByEntity(item.id);
			}
		}
		else
		{
			LogicLog.LogError($"region={region.CfgRegionInstance.Id}, 根据TagOrMcid[{actualValue}]找不到任何实体。");
		}
		ListPool<LevelEntity>.Put(list);
	}
}
