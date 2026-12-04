using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EOnBeforeGetDamage)]
public class OnBeforeGetDamageEventListener : PassiveEventListenerBase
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
		if (!(args is OnBeforeGetDamageCommandArgs { CurApplyDamageInfo: not null } onBeforeGetDamageCommandArgs))
		{
			return false;
		}
		if (EventParamC.Count > 0 && EventParamC[0] > 0 && !onBeforeGetDamageCommandArgs.CurApplyDamageInfo.IsCanKillEntity)
		{
			return false;
		}
		if (!CheckGameplayTag(operationID, skillInfo, selfID, senderID, onBeforeGetDamageCommandArgs))
		{
			return false;
		}
		List<int> eventParamD = EventParamD;
		if (eventParamD.Count > 0)
		{
			Entity entity = _world.GetEntity(senderID);
			if (entity == null || !entity.HasAnyTags(eventParamD))
			{
				return false;
			}
		}
		if (!CheckNum(operationID, skillInfo, selfID, senderID, onBeforeGetDamageCommandArgs))
		{
			return false;
		}
		return true;
	}

	private bool CheckNum(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, OnBeforeGetDamageCommandArgs args)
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

	private bool CheckGameplayTag(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, OnBeforeGetDamageCommandArgs args)
	{
		if (EventParamC.Count <= 2)
		{
			return true;
		}
		EGamePlayTagMatchType byIndex = (EGamePlayTagMatchType)EventParamC.GetByIndex(1);
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.Initialize(EventParamC.Count - 2);
		for (int i = 2; i < EventParamC.Count; i++)
		{
			obj.AddTag(_world, EventParamC[i]);
		}
		GamePlayTagContainerCfg obj2 = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		if (args.CurApplyDamageInfo.DamageTags != null)
		{
			obj2.Initialize(args.CurApplyDamageInfo.DamageTags.Count);
			for (int j = 0; j < args.CurApplyDamageInfo.DamageTags?.Count; j++)
			{
				obj2.AddTag(_world, args.CurApplyDamageInfo.DamageTags[j]);
			}
		}
		bool result = obj2.HasTagByMatchType(_world, obj, byIndex);
		CommonObjectPool.Instance().RecycleToPool(ref obj2);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
		return result;
	}
}
