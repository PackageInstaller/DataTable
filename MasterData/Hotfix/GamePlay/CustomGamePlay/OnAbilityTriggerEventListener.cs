#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EOnAbilityTrigger)]
public class OnAbilityTriggerEventListener : PassiveEventListenerBase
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
		if (!(args is OnAbilityTriggerCommandArgs onAbilityTriggerCommandArgs))
		{
			Log.Error($"[OnAbilityTriggerEventListener] {operationID} skill:{skillInfo?.SkillID ?? 0} 监听器参数解析失败，请检查前置逻辑");
			return false;
		}
		AbilityBase ability = onAbilityTriggerCommandArgs.Ability;
		if (ability == null)
		{
			return false;
		}
		switch (EventParamC[0])
		{
		case 0:
		{
			bool flag = false;
			for (int j = 1; j < EventParamC.Count; j++)
			{
				if (EventParamC[j] == ability.AbilityID)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
			break;
		}
		case 1:
		{
			AbilityCfg abilityCfg = ability.GetAbilityCfg();
			if (abilityCfg == null)
			{
				return false;
			}
			int matchType = ((EventParamC.Count >= 1) ? EventParamC[1] : 0);
			GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			obj.Initialize(EventParamC.Count - 2);
			for (int i = 2; i < EventParamC.Count; i++)
			{
				obj.AddTag(_world, EventParamC[i]);
			}
			if (!abilityCfg.AbilityTag.HasTagByMatchType(_world, obj, (EGamePlayTagMatchType)matchType))
			{
				return false;
			}
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			break;
		}
		}
		return true;
	}
}
