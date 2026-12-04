#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EProgressAccumulate)]
public class EnergyProgressAccumulateEventListener : PassiveEventListenerBase
{
	public override void OnEventInvoke(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		if (CheckEventCondition(operationID, skillInfo, selfID, senderID, args))
		{
			skillInfo.TryTrigger(_world, new PassiveTriggerParams
			{
				senderId = senderID,
				args = args
			});
		}
	}

	public override void OnRemoveEventInvoke(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		if (CheckEventCondition(operationID, skillInfo, selfID, senderID, args))
		{
			skillInfo.TryRemove(selfID, senderID, args);
		}
	}

	private bool CheckEventCondition(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		if (!(args is ProgressAccumulateArgs progressAccumulateArgs))
		{
			Log.Error($"[EnergyProgressAccumulateEventListener] {operationID} skill:{skillInfo?.SkillID ?? 0} 监听器参数解析失败，请检查前置逻辑");
			return false;
		}
		EnergyProgressBase energyProgressBase = progressAccumulateArgs.EnergyProgressBase;
		if (energyProgressBase == null || (uint)(byte)EventParamC[0] != (uint)energyProgressBase.EnergyProgressType)
		{
			return false;
		}
		float accumulateNum = progressAccumulateArgs.AccumulateNum;
		float num = (float)EventParamD[0] * 0.001f;
		if (accumulateNum > 0f)
		{
			if (energyProgressBase.CurrentProgressValue - accumulateNum < energyProgressBase.CurrentValue.GetPercentToValue(num) && energyProgressBase.Percent >= num)
			{
				return true;
			}
		}
		else if (accumulateNum < 0f && energyProgressBase.CurrentProgressValue - accumulateNum >= energyProgressBase.CurrentValue.GetPercentToValue(num) && energyProgressBase.Percent < num)
		{
			return true;
		}
		return false;
	}
}
