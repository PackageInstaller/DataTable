using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecPlayOrStopEntityEffect : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamPlayOrStopEntityEffect execParamPlayOrStopEntityEffect = _config as ExecParamPlayOrStopEntityEffect;
		if (!execParamPlayOrStopEntityEffect.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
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
		foreach (LevelEntity item in list)
		{
			item.ChangeBindEffect(execParamPlayOrStopEntityEffect.effectCid, execParamPlayOrStopEntityEffect.bindPointCid, execParamPlayOrStopEntityEffect.isAdd);
		}
		region.NotifyPlayOrStopEntityEffect(player, list, execParamPlayOrStopEntityEffect.effectCid, execParamPlayOrStopEntityEffect.bindPointCid, execParamPlayOrStopEntityEffect.isAdd);
		ListPool<LevelEntity>.Put(list);
	}
}
