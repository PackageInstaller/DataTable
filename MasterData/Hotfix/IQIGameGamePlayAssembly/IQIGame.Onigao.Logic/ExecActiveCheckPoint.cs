using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecActiveCheckPoint : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamActiveCheckPoint execParamActiveCheckPoint = _config as ExecParamActiveCheckPoint;
		if (!execParamActiveCheckPoint.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		bool isToActive = execParamActiveCheckPoint.isToActive;
		LevelEntity levelEntity = ((actualValue == 0) ? triggerEntity : region.GetEntityByTagOrMcid(actualValue));
		if (levelEntity == null)
		{
			LogicLog.LogError($"找不到实体，tagOrMcid：{actualValue}");
			return;
		}
		if (!levelEntity.HasDynamicParam(EntityDynamicParamType.CheckPoint))
		{
			LogicLog.LogError($"指定实体不是存档点，tagOrMcid：{actualValue}");
			return;
		}
		EntityPropCheckPoint entityPropCheckPoint = levelEntity.GetDynamicProperty(EntityDynamicPropertyType.CheckPoint) as EntityPropCheckPoint;
		if (entityPropCheckPoint.isActive != isToActive)
		{
			entityPropCheckPoint.isActive = isToActive;
			region.NotifyActiveCheckPoint(player, levelEntity, entityPropCheckPoint.isActive);
		}
	}
}
