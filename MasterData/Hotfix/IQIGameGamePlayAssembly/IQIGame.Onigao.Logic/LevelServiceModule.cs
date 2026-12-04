using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public static class LevelServiceModule
{
	public static int ExecUnit(LevelPlayer player, LevelRegion region, LevelServiceUnit unit, bool isEntityService, out bool needBreak, out bool canRelease)
	{
		if (unit.disabled)
		{
			needBreak = false;
			canRelease = !isEntityService;
			return 0;
		}
		bool flag = unit.CheckCondition(player);
		ServiceBreakType breakType = unit.breakType;
		int result;
		if (unit.delay <= 0)
		{
			result = unit.Execute(player, flag);
			canRelease = !isEntityService;
		}
		else
		{
			if (region == null)
			{
				region = player?.region;
			}
			if (region == null)
			{
				LogicLog.LogError("延迟服务执行失败，找不到地区。");
				result = 0;
				canRelease = true;
			}
			else
			{
				region.level.delayServiceMgr.AddDelayService(player, unit, flag ? DelayServiceCondition.True : DelayServiceCondition.False, !isEntityService);
				result = unit.GetCanExecCount(flag);
				canRelease = false;
			}
		}
		if (((breakType == ServiceBreakType.OnSucceeded) & flag) || (breakType == ServiceBreakType.OnFailed && !flag))
		{
			needBreak = true;
		}
		else
		{
			needBreak = false;
		}
		return result;
	}

	public static void TriggerSystemServices(LevelRegion region, LevelPlayer player, LevelEntity entity, IReadOnlyList<int> services)
	{
		if ((player != null && player.entity.isOccupied) || (entity != null && entity.isOccupied))
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < services.Count; i++)
		{
			int num2 = services.get_Item(i);
			if (num2 == 0)
			{
				continue;
			}
			region.gameplayConfig.services.TryGetValue(num2, out var value);
			for (int j = 0; j < value.serviceUnits.Count; j++)
			{
				LevelServiceUnitConfig unitConfig = value.serviceUnits.get_Item(j);
				LevelServiceUnit levelServiceUnit = ClassPool.Get<LevelServiceUnit>();
				levelServiceUnit.Init(value.id, j, unitConfig, entity);
				num += ExecUnit(player, region, levelServiceUnit, isEntityService: false, out var needBreak, out var canRelease);
				if (canRelease)
				{
					ClassPool.Put(levelServiceUnit);
				}
				if (needBreak)
				{
					break;
				}
			}
		}
		LogicLog.Log($"尝试触发独立服务，成功运行的执行数量：{num}");
	}

	public static void TriggerSystemServices(LogicPlayer logicPlayer, IReadOnlyList<int> services)
	{
		LevelPlayer levelPlayer = logicPlayer.levelPlayer;
		if (levelPlayer != null && levelPlayer.region != null)
		{
			TriggerSystemServices(levelPlayer.region, levelPlayer, null, services);
		}
	}

	public static bool TriggerInteractiveEntity(LevelPlayer player, LevelEntity entity, ServiceTriggerType triggerType, object dynamicParam = null, TrigValueTypeParam valueTypeParam = default(TrigValueTypeParam))
	{
		if (entity.isAvailable)
		{
			bool flag = entity.TryTriggerService(player, triggerType, dynamicParam, valueTypeParam);
			if (!flag)
			{
				flag = entity.TryTriggerService(player, ServiceTriggerType.NoServiceTiggeredWhenInteract, dynamicParam, valueTypeParam);
			}
			return flag;
		}
		return false;
	}

	public static bool CanTriggerBuff(ServiceTriggerType triggerType)
	{
		switch (triggerType)
		{
		case ServiceTriggerType.None:
		case ServiceTriggerType.MoveInRange:
		case ServiceTriggerType.EntityStopNavigation:
		case ServiceTriggerType.NoServiceTiggeredWhenInteract:
		case ServiceTriggerType.SwitchPhysicalArea:
			return false;
		default:
			return true;
		}
	}
}
