#define LOG_WARNING
#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EOnMoveStateEnter)]
public class OnMoveStateEnterListener : PassiveEventListenerBase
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
		int num = -1;
		if (EventParamC.Count >= 1)
		{
			num = EventParamC[0];
		}
		else
		{
			Log.Warning("[PassiveSkill]EventParamC <1,Please Check SkillID:" + skillInfo.GetCfg().Id);
		}
		if (!(args is MoveStateEnterCommandArgs moveStateEnterCommandArgs))
		{
			Log.Error($"[OnAbilityTriggerEventListener] {operationID} skill:{skillInfo?.SkillID ?? 0} 监听器参数解析失败，请检查前置逻辑");
			return false;
		}
		if (moveStateEnterCommandArgs.MoveStateIndex == num || num == -1)
		{
			return true;
		}
		return false;
	}
}
