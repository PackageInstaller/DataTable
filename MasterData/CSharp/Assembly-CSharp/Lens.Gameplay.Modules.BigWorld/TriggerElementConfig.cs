using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal static class TriggerElementConfig
{
	public static void Parse(ConfigTTriggerElementParams triggerParams, TriggerElementContext context)
	{
		context.TriggerType = triggerParams.triggerType;
		context.TriggerTargetType = (int)triggerParams.triggerTargetType;
		context.ZeroTriggerTargetType = (int)triggerParams.zeroTriggerTargetType;
		context.FinishTriggerTargetType = (int)triggerParams.finishTriggerTargetType;
		context.TriggerParam1 = triggerParams.triggerParam1;
		context.TriggerParam2 = triggerParams.triggerParam2;
		context.CfgTriggerCounter = triggerParams.triggerCounter;
		context.TriggerIntervalCount = 0;
		context.TriggerIntervalTimes = triggerParams.triggerIntervalTimes;
		context.CurrentTriggerFrequency = 0;
		context.TriggerConditionType = triggerParams.triggerConditionType;
		context.ZeroTriggerConditionType = triggerParams.zeroTriggerConditionType;
		context.FinishTriggerConditionType = triggerParams.finishTriggerConditionType;
		context.DeleteChildElementWhenFree = triggerParams.deleteChildElement;
		context.CfgTriggerFrequency = triggerParams.triggerFrequency;
		context.TriggerInterval = triggerParams.triggerInv / 1000.ToFloat();
		context.TriggerTargetParam1 = triggerParams.triggerTargetParam1;
		context.TriggerTargetParam2 = triggerParams.triggerTargetParam2;
		context.ZeroTriggerTargetParam1 = triggerParams.zeroTriggerTargetParam1;
		context.ZeroTriggerTargetParam2 = triggerParams.zeroTriggerTargetParam2;
		context.FinishTriggerTargetParam1 = triggerParams.finishTriggerTargetParam1;
		context.FinishTriggerTargetParam2 = triggerParams.finishTriggerTargetParam2;
		context.StackTriggerType = triggerParams.stackTriggerType;
		if (context.TriggerType == EElementTriggerType.TimeEvent)
		{
			context.Interval = context.TriggerParam2 / 1000.ToFloat();
		}
		context.ZeroEffectList = triggerParams.zeroEffectList;
		context.TriggerEffectList = triggerParams.triggerEffectList;
		context.FinishEffectList = triggerParams.finishEffectList;
		context.TriggerConditionList = triggerParams.triggerConditionList;
		context.ZeroTriggerConditionList = triggerParams.zeroTriggerConditionList;
		context.FinishTriggerConditionList = triggerParams.finishTriggerConditionList;
		context.SwitchElementMap?.Clear();
	}

	public static bool IsTimeTrigger(TriggerElementContext context)
	{
		return context.TriggerType == EElementTriggerType.TimeEvent;
	}

	public static bool IsEventTrigger(TriggerElementContext context)
	{
		return context.TriggerType == EElementTriggerType.TriggerEvent;
	}

	public static bool IsLoopEvent(TriggerElementContext context)
	{
		if (context.TriggerType == EElementTriggerType.TimeEvent)
		{
			return context.TriggerParam1 == 1;
		}
		return false;
	}

	public static bool IsTimerEvent(TriggerElementContext context)
	{
		if (context.TriggerType == EElementTriggerType.TimeEvent)
		{
			return context.TriggerParam1 == 0;
		}
		return false;
	}

	public static bool IsBattleStatePollTrigger(TriggerElementContext context)
	{
		if (context.TriggerType != EElementTriggerType.TriggerEvent)
		{
			return false;
		}
		EElementTriggerEventType triggerParam = (EElementTriggerEventType)context.TriggerParam1;
		if (triggerParam != EElementTriggerEventType.EnterBattle)
		{
			return triggerParam == EElementTriggerEventType.LeaveBattle;
		}
		return true;
	}

	public static int GetTriggerLimit(TriggerElementContext context)
	{
		if (context.TriggerType == EElementTriggerType.TimeEvent)
		{
			return context.CfgTriggerFrequency;
		}
		if (context.TriggerType == EElementTriggerType.TriggerEvent)
		{
			if (context.CfgTriggerCounter != 0)
			{
				return context.CfgTriggerCounter;
			}
			return 1;
		}
		return context.CfgTriggerCounter;
	}

	public static bool ShouldIgnoreZeroTrigger(TriggerElementContext context)
	{
		if (context.TimeExeFirstFrame)
		{
			return context.TriggerType == EElementTriggerType.TimeEvent;
		}
		return false;
	}
}
