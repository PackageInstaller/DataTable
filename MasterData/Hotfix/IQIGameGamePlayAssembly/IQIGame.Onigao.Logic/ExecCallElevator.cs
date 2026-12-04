using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecCallElevator : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		if (triggerEntity?.GetDynamicParam(EntityDynamicParamType.Elevator) != null)
		{
			LogicLog.LogError("电梯自身不能执行【呼叫电梯】服务（type：21），以避免【使用电梯】（type：13）与其混用（验证方式不用）。");
			return;
		}
		ExecParamCallElevator execParamCallElevator = _config as ExecParamCallElevator;
		if (!execParamCallElevator.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		bool flag = execParamCallElevator.type == 1;
		int param = execParamCallElevator.param;
		LevelEntity entityByTagOrMcid = region.GetEntityByTagOrMcid(actualValue);
		if (entityByTagOrMcid == null || !entityByTagOrMcid.HasDynamicParam(EntityDynamicParamType.Elevator))
		{
			LogicLog.LogError($"找不到指定实体或指定实体并非电梯。实体mcid{entityByTagOrMcid?.entityConfig?.id}");
			return;
		}
		if (region.IsRunningElevator(entityByTagOrMcid.id))
		{
			LogicLog.LogWarning($"呼叫电梯失败，当前电梯正在运行。entity：{entityByTagOrMcid.entityConfig.id}");
			return;
		}
		EntityPropElevator entityPropElevator = entityByTagOrMcid.GetDynamicProperty(EntityDynamicPropertyType.Elevator) as EntityPropElevator;
		int num = 0;
		if (flag)
		{
			if (param == -1)
			{
				LogicLog.LogError("暂不支持type == 1，param == -1");
			}
			else
			{
				num = param;
			}
		}
		else
		{
			num = entityPropElevator.curFloor + param;
			if (num < 0)
			{
				num = 0;
			}
			if (num >= entityPropElevator.floorActiveList.Length)
			{
				num = entityPropElevator.floorActiveList.Length - 1;
			}
		}
		if (num != entityPropElevator.curFloor)
		{
			bool[] floorActiveList = entityPropElevator.floorActiveList;
			if (num > floorActiveList.Length || !floorActiveList[num])
			{
				LogicLog.LogError($"目标楼层非法或楼层未激活。目标楼层：{num}。");
				return;
			}
			region.level.CheckSaveInstantly();
			region.StartElevator(player, entityByTagOrMcid, num, isRideMode: false);
		}
	}
}
