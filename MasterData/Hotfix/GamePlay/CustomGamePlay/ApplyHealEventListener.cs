using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EApplyHeal)]
public class ApplyHealEventListener : PassiveEventListenerBase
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
		ApplyHealCommandArgs applyHealCommandArgs = args as ApplyHealCommandArgs;
		if (CheckTags(operationID, skillInfo, selfID, senderID, applyHealCommandArgs))
		{
			return CheckNum(operationID, skillInfo, selfID, senderID, applyHealCommandArgs);
		}
		return false;
	}

	private bool CheckTags(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, ApplyHealCommandArgs applyHealCommand)
	{
		if (EventParamC.Count == 0)
		{
			return true;
		}
		EGamePlayTagMatchType matchType = ((EventParamC.Count > 0) ? ((EGamePlayTagMatchType)EventParamC[0]) : EGamePlayTagMatchType.HasAny);
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.Initialize(EventParamC.Count - 1);
		for (int i = 1; i < EventParamC.Count; i++)
		{
			obj.AddTag(_world, EventParamC[i]);
		}
		bool result = applyHealCommand.ApplyHealInfo.GetGamePlayTagContainer().HasTagByMatchType(_world, obj, matchType);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
		return result;
	}

	private bool CheckNum(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, ApplyHealCommandArgs args)
	{
		if (EventParamE.Count == 0)
		{
			return true;
		}
		int byIndex = EventParamE.GetByIndex(0);
		float b = (float)EventParamE.GetByIndex(1) * 0.001f;
		float a = (float)args.ApplyHealInfo.RealHealNum.HealthNum + (float)args.ApplyHealInfo.RealHealNum.ArmorNum;
		return CheckCompareNum(a, b, byIndex);
	}
}
