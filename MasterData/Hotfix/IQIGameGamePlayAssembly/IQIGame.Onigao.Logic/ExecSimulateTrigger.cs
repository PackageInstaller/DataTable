using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecSimulateTrigger : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamSimulateTrigger execParamSimulateTrigger = _config as ExecParamSimulateTrigger;
		if (!execParamSimulateTrigger.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		ServiceTriggerType triggerType = execParamSimulateTrigger.triggerType;
		BaseServiceTriggerConfig triggerConfig = execParamSimulateTrigger.triggerConfig;
		if (actualValue == 0)
		{
			LogicLog.LogError($"执行{37}不支持tag == 0。");
			return;
		}
		TrigValueTypeParam valueTypeParam = default;
		switch (triggerType)
		{
		case ServiceTriggerType.EntityState:
		case ServiceTriggerType.EnterOrLeaveArea:
			valueTypeParam.param1 = ((triggerConfig as TrigParamEnterOrLeaveArea).isRequireEnter ? 1 : 0);
			break;
		case ServiceTriggerType.SwitchPhysicalArea:
		{
			TrigParamSwitchPhysicalArea trigParamSwitchPhysicalArea = triggerConfig as TrigParamSwitchPhysicalArea;
			valueTypeParam.param1 = (trigParamSwitchPhysicalArea.isOut ? 1 : 0);
			break;
		}
		default:
			LogicLog.LogError($"执行{37}不支持触发类型 {triggerType}。");
			return;
		case ServiceTriggerType.Interact:
		case ServiceTriggerType.UnderAttack:
		case ServiceTriggerType.EntityStopNavigation:
		case ServiceTriggerType.NoServiceTiggeredWhenInteract:
		case ServiceTriggerType.EntityBorn:
		case ServiceTriggerType.TeleportArrive:
			break;
		}
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		region.GetEntitiesByTagOrMcid(actualValue, list);
		foreach (LevelEntity item in list)
		{
			if (triggerType == ServiceTriggerType.Interact)
			{
				LevelServiceModule.TriggerInteractiveEntity(player, item, ServiceTriggerType.Interact);
			}
			else
			{
				item.TryTriggerService(player, triggerType, null, valueTypeParam);
			}
		}
		ListPool<LevelEntity>.Put(list);
	}
}
