using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecSwitchElevatorFloor : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamSwitchElevatorFloor execParamSwitchElevatorFloor = _config as ExecParamSwitchElevatorFloor;
		if (!execParamSwitchElevatorFloor.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		LevelEntity levelEntity = ((actualValue == 0) ? triggerEntity : region.GetEntityByTagOrMcid(actualValue));
		if (!(levelEntity?.GetDynamicParam(EntityDynamicParamType.Elevator) is EntityParamElevator))
		{
			LogicLog.LogError("没有找到电梯实体。TagOrMcid：" + actualValue);
			return;
		}
		foreach (KeyValuePair<int, bool> floor in execParamSwitchElevatorFloor.floors)
		{
			int key = floor.Key;
			bool value = floor.Value;
			EntityPropElevator entityPropElevator = levelEntity.GetDynamicProperty(EntityDynamicPropertyType.Elevator) as EntityPropElevator;
			if (key < 0 || key >= entityPropElevator.floorActiveList.Length)
			{
				LogicLog.LogError("楼层参数错误。楼层：" + key);
				break;
			}
			entityPropElevator.floorActiveList[key] = value;
		}
	}
}
