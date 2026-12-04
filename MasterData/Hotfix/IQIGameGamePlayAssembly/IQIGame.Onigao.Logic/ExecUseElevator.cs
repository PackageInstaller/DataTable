using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecUseElevator : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		if (!(_config as ExecParamUseElevtor).tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		LevelEntity levelEntity = ((actualValue == 0) ? triggerEntity : region.GetEntityByTagOrMcid(actualValue));
		if (levelEntity == null)
		{
			LogicLog.LogError($"找不到电梯:{actualValue}.");
		}
		else
		{
			if (region.IsRunningElevator(levelEntity.id))
			{
				return;
			}
			EntityParamElevator obj = levelEntity.GetDynamicParam(EntityDynamicParamType.Elevator) as EntityParamElevator;
			EntityPropElevator entityPropElevator = levelEntity.GetDynamicProperty(EntityDynamicPropertyType.Elevator) as EntityPropElevator;
			int curFloor = entityPropElevator.curFloor;
			bool flag = false;
			int num = curFloor + 1;
			int count = obj.floors.Count;
			for (int i = 0; i < count; i++)
			{
				int num2 = (num + i) % count;
				if (entityPropElevator.floorActiveList[num2])
				{
					num = num2;
					flag = true;
					break;
				}
			}
			if (!flag || num == curFloor)
			{
				LogicLog.LogError("除了当前层以外，没有找到其他的已激活楼层。");
				return;
			}
			player.level.CheckSaveInstantly();
			region.StartElevator(player, levelEntity, num, isRideMode: true);
		}
	}
}
