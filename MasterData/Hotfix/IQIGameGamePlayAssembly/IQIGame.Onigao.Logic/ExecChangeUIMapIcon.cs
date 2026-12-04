using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecChangeUIMapIcon : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeUIMapIcon execParamChangeUIMapIcon = _config as ExecParamChangeUIMapIcon;
		if (!execParamChangeUIMapIcon.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (actualValue == 0)
		{
			list.Add(triggerEntity);
		}
		else
		{
			region.GetEntitiesByTagOrMcid(actualValue, list);
		}
		if (list.Count == 0)
		{
			LogicLog.LogError($"找不到指定的实体，rag or id：{actualValue}");
			ListPool<LevelEntity>.Put(list);
			return;
		}
		foreach (LevelEntity item in list)
		{
			item.customMapUIEntityCid = execParamChangeUIMapIcon.mapUIEntityCid;
		}
		region.NotifyMapUIEntityIconChange(player, list, execParamChangeUIMapIcon.mapUIEntityCid);
		ListPool<LevelEntity>.Put(list);
	}
}
