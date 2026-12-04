#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EEnterAIState)]
public class EnterAIStateEventListener : PassiveEventListenerBase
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
		if (!(args is EnterAIStateCommandArgs enterAIStateCommandArgs))
		{
			Log.Error($"[EnterAIStateEventListener] {operationID} skill:{skillInfo?.SkillID ?? 0} 监听器参数解析失败，请检查前置逻辑");
			return false;
		}
		int num = EventParamC[0];
		int aIStateIndex = enterAIStateCommandArgs.AIStateIndex;
		if (num == aIStateIndex)
		{
			return true;
		}
		return false;
	}
}
