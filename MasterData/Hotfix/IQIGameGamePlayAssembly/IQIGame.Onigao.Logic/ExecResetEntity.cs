using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecResetEntity : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamResetEntity execParamResetEntity = _config as ExecParamResetEntity;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (!LgLevelEntityUtil.GetEntitiesByDynCfgKeys(region, triggerEntity, execParamResetEntity.tagOrMcid, list, includeHide: true))
		{
			ListPool<LevelEntity>.Put(list);
			LogicLog.LogError(string.Format("根据配置未找到任何实体。 Region = {0}, service: {1}, 执行: 重置实体。triggerEntity is null? {2}, tagOrMcid：{3}", region.CfgRegionInstance.Id, serviceCid, triggerEntity == null, (execParamResetEntity.tagOrMcid != null && execParamResetEntity.tagOrMcid.Count > 0) ? string.Join(',', execParamResetEntity.tagOrMcid) : "空"));
		}
		else
		{
			region.ResetEntities(player, list, cleanBuffEvenIsSave: false);
			ListPool<LevelEntity>.Put(list);
		}
	}
}
