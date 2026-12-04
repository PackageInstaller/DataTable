using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EHurt)]
public class OnBeHurtEventListener : PassiveEventListenerBase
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
		OnHurtCommandArgs args2 = args as OnHurtCommandArgs;
		if (!CheckDamageKill(operationID, skillInfo, selfID, senderID, args2))
		{
			return false;
		}
		if (!CheckNum(operationID, skillInfo, selfID, senderID, args2))
		{
			return false;
		}
		if (!CheckTag(operationID, skillInfo, selfID, senderID, args2))
		{
			return false;
		}
		return true;
	}

	private bool CheckDamageKill(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, OnHurtCommandArgs args)
	{
		if (EventParamC.Count > 0 && EventParamC[0] == 1 && !args.CurApplyDamageInfo.IsDamageKillEntity)
		{
			return false;
		}
		return true;
	}

	private bool CheckNum(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, OnHurtCommandArgs args)
	{
		if (EventParamE.Count == 0)
		{
			return true;
		}
		int byIndex = EventParamE.GetByIndex(0);
		float b = (float)EventParamE.GetByIndex(1) * 0.001f;
		float a = args.CurApplyDamageInfo.DamageNum.TotalDamageNum;
		return CheckCompareNum(a, b, byIndex);
	}

	private bool CheckTag(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, OnHurtCommandArgs args)
	{
		if (EventParamD.Count <= 1)
		{
			return true;
		}
		int byIndex = EventParamD.GetByIndex(0);
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.Initialize(EventParamD.Count - 1);
		for (int i = 1; i < EventParamD.Count; i++)
		{
			obj.AddTag(_world, EventParamD[i]);
		}
		GamePlayTagContainerCfg obj2 = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		if (args.CurApplyDamageInfo.DamageTags != null)
		{
			obj2.AddTagListToContainer(_world, args.CurApplyDamageInfo.DamageTags);
		}
		bool result = obj2.HasTagByMatchType(_world, obj, (EGamePlayTagMatchType)byIndex);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
		CommonObjectPool.Instance().RecycleToPool(ref obj2);
		return result;
	}
}
