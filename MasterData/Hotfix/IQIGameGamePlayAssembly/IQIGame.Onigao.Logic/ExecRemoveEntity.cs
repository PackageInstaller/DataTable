using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecRemoveEntity : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamRemoveEntity execParamRemoveEntity = _config as ExecParamRemoveEntity;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (!LgLevelEntityUtil.GetEntitiesByDynCfgKeys(region, triggerEntity, execParamRemoveEntity.tagOrMcid, list, includeHide: true))
		{
			ListPool<LevelEntity>.Put(list);
			LogicLog.LogError(string.Format("根据配置未找到任何实体。 Region = {0}, service: {1}, 执行: 移除实体。triggerEntity is null? {2}, tagOrMcid：{3}", region.CfgRegionInstance.Id, serviceCid, triggerEntity == null, (execParamRemoveEntity.tagOrMcid != null && execParamRemoveEntity.tagOrMcid.Count > 0) ? string.Join(',', execParamRemoveEntity.tagOrMcid) : "空"));
		}
		else
		{
			region.RemoveEntitys(list);
			region.UpdateRemoveEntities(player, list);
			ListPool<LevelEntity>.Put(list);
		}
	}
}
