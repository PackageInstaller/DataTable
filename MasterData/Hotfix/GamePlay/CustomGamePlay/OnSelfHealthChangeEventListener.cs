using CSnap.Math;
using cfg.common;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EOnHealthChange)]
public class OnSelfHealthChangeEventListener : PassiveEventListenerBase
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

	public bool CheckCondition(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		if (EventParamC.Count == 0)
		{
			return true;
		}
		if (args is OnSelfPropertyChangeArgs onSelfPropertyChangeArgs)
		{
			float num = (float)EventParamC.GetByIndex(0) * 0.001f;
			int byIndex = EventParamC.GetByIndex(1);
			if (EPropertyEnum.Health != onSelfPropertyChangeArgs.PropertyEnum)
			{
				return false;
			}
			if (math.abs(onSelfPropertyChangeArgs.ChangeNum) < num)
			{
				return false;
			}
			if ((byIndex == 1 && onSelfPropertyChangeArgs.ChangeNum > 0f) || (byIndex == 2 && onSelfPropertyChangeArgs.ChangeNum < 0f))
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
