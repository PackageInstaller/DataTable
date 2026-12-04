using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecSetObstacleActivation : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamSetObstacleActivation execParamSetObstacleActivation = _config as ExecParamSetObstacleActivation;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (!LgLevelEntityUtil.GetEntitiesByDynCfgKeys(region, triggerEntity, execParamSetObstacleActivation.tagOrMcid, list))
		{
			ListPool<LevelEntity>.Put(list);
			LogicLog.LogError(string.Format("根据配置未找到任何实体。 Region = {0}, service: {1}, 执行: 激活/关闭实体阻挡。triggerEntity is null? {2}, tagOrMcid：{3}", region.CfgRegionInstance.Id, serviceCid, triggerEntity == null, (execParamSetObstacleActivation.tagOrMcid != null && execParamSetObstacleActivation.tagOrMcid.Count > 0) ? string.Join(',', execParamSetObstacleActivation.tagOrMcid) : "空"));
			return;
		}
		bool isObstacleActive = execParamSetObstacleActivation.isObstacleActive;
		foreach (LevelEntity item in list)
		{
			item.SetObstacleActive(isObstacleActive);
		}
		region.NotifyEntityObstacleChange(player, list, isObstacleActive);
		ListPool<LevelEntity>.Put(list);
	}
}
