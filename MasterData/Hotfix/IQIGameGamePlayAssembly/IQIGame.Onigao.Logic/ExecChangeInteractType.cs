using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public class ExecChangeInteractType : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeInteractType execParamChangeInteractType = _config as ExecParamChangeInteractType;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (!LgLevelEntityUtil.GetEntitiesByDynCfgKeys(region, triggerEntity, execParamChangeInteractType.tagOrMcid, list))
		{
			ListPool<LevelEntity>.Put(list);
			LogicLog.LogError(string.Format("根据配置未找到任何实体。 Region = {0}, service: {1}, 执行: 改变实体交互类型。triggerEntity is null? {2}, tagOrMcid：{3}", region.CfgRegionInstance.Id, serviceCid, triggerEntity == null, (execParamChangeInteractType.tagOrMcid != null && execParamChangeInteractType.tagOrMcid.Count > 0) ? string.Join(',', execParamChangeInteractType.tagOrMcid) : "空"));
			return;
		}
		byte interactType = execParamChangeInteractType.interactType;
		foreach (LevelEntity item in list)
		{
			item.SetInteractType(interactType, syncToClientIfChanged: false);
		}
		region.UpdateEntities(player, list, LevelEntityShowHideAction.None, stopMoveAndSyncPos: false);
		ListPool<LevelEntity>.Put(list);
	}
}
