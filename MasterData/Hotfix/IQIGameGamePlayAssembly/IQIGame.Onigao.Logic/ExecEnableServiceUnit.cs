using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecEnableServiceUnit : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamEnableServiceUnit execParamEnableServiceUnit = _config as ExecParamEnableServiceUnit;
		if (!execParamEnableServiceUnit.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		int service = execParamEnableServiceUnit.service;
		int serviceUnitIndex = execParamEnableServiceUnit.serviceUnitIndex;
		bool enable = execParamEnableServiceUnit.enable;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (actualValue == 0)
		{
			if (triggerEntity != null)
			{
				triggerEntity.EnableServiceUnit(service, serviceUnitIndex, enable);
				list.Add(triggerEntity);
			}
		}
		else
		{
			region.GetEntitiesByTagOrMcid(actualValue, list, includeInactive: true);
			foreach (LevelEntity item in list)
			{
				item.EnableServiceUnit(service, serviceUnitIndex, enable);
			}
		}
		if (list.Count == 0)
		{
			LogicLog.LogError($"region={region.CfgRegionInstance.Id}, 根据TagOrMcid[{actualValue}]找不到任何实体。");
		}
		ListPool<LevelEntity>.Put(list);
	}
}
