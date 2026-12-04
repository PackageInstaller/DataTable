using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecCancelNavigation : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamCancelNavigation execParamCancelNavigation = _config as ExecParamCancelNavigation;
		if (!execParamCancelNavigation.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		bool isTriggerService = execParamCancelNavigation.isTriggerService;
		bool isTeleportToFinalDestination = execParamCancelNavigation.isTeleportToFinalDestination;
		LevelEntity levelEntity = ((actualValue == 0) ? triggerEntity : region.GetEntityByTagOrMcid(actualValue));
		if (levelEntity == null)
		{
			LogicLog.LogError($"没有找到实体，tagOrMcid：{actualValue}");
			return;
		}
		LgNpcNavAssistantComponent component = levelEntity.GetComponent<LgNpcNavAssistantComponent>();
		if (component != null && !component.navIsComplete)
		{
			if (component.combinedWithOtherComponent)
			{
				LogicLog.LogError("停止寻路失败，当前寻路组件并非自我管理，请通过其他功能停止，如循环表演（LgEntityRoutineActComponent）");
			}
			else if (isTeleportToFinalDestination)
			{
				component.StopAndDestroy(isTriggerService, component.finalDestination);
			}
			else
			{
				component.StopAndDestroy(isTriggerService, levelEntity.position);
			}
		}
	}
}
