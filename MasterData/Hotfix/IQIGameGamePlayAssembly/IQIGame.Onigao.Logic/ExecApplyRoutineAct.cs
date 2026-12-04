using System;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

[Obsolete]
public class ExecApplyRoutineAct : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamApplyRoutineAct execParamApplyRoutineAct = _config as ExecParamApplyRoutineAct;
		if (!execParamApplyRoutineAct.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		_ = execParamApplyRoutineAct.actId;
		if (((actualValue == 0) ? triggerEntity : region.GetEntityByTagOrMcid(actualValue)) == null)
		{
			LogicLog.LogError($"region={region.CfgRegionInstance.Id}, 根据tagOrMcid[{actualValue}]找不到实体。");
		}
	}
}
