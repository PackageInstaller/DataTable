using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecChangeEntityAsset : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeEntityAsset execParamChangeEntityAsset = _config as ExecParamChangeEntityAsset;
		if (!execParamChangeEntityAsset.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("根据动态参数找不到tag或mcid。");
			return;
		}
		if (actualValue == -1)
		{
			LogicLog.LogError("改变实体资源执行不支持tagOrMcid == -1。");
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
			if (list.Count == 0)
			{
				ListPool<LevelEntity>.Put(list);
				LogicLog.LogError($"region={region.CfgRegionInstance.Id}, 根据tag或mcid {actualValue} 找不到任何实体。");
				return;
			}
		}
		foreach (LevelEntity item in list)
		{
			item.customEntityCid = execParamChangeEntityAsset.entityCid;
		}
		region.UpdateCustomEntityCid(player, list, execParamChangeEntityAsset.entityCid);
		ListPool<LevelEntity>.Put(list);
	}
}
