#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EOutAIState)]
public class OutAIStateEventListener : PassiveEventListenerBase
{
	public override void OnEventInvoke(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		if (CheckCondition(operationID, skillInfo, selfID, senderID, args))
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
		if (CheckCondition(operationID, skillInfo, selfID, senderID, args))
		{
			skillInfo.TryRemove(selfID, senderID, args);
		}
	}

	private bool CheckCondition(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		if (!(args is OutAIStateCommandArgs outAIStateCommandArgs))
		{
			Log.Error($"[OutAIStateEventListener] {operationID} skill:{skillInfo?.SkillID ?? 0} 监听器参数解析失败，请检查前置逻辑");
			return false;
		}
		int num = EventParamC[0];
		int aIStateIndex = outAIStateCommandArgs.AIStateIndex;
		if (num == aIStateIndex)
		{
			return true;
		}
		return false;
	}
}
