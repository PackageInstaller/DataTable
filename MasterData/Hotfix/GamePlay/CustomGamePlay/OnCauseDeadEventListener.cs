using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[PassiveEvent(CommandID.ECauseDead)]
public class OnCauseDeadEventListener : PassiveEventListenerBase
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
		List<int> eventParamC = skillInfo.GetCfg().EventParamC;
		Entity entity = _world.GetEntity(senderID);
		if (!(args is OnDeadCommanArgs causeDamageCommandArgs))
		{
			return false;
		}
		if (entity == null)
		{
			return false;
		}
		if (!CheckParamD(operationID, skillInfo, selfID, senderID, causeDamageCommandArgs))
		{
			return false;
		}
		if (eventParamC.Count > 0 && !entity.HasAnyTags(eventParamC))
		{
			return false;
		}
		return true;
	}

	private bool CheckParamD(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, OnDeadCommanArgs causeDamageCommandArgs)
	{
		if (EventParamD != null && EventParamD.Count > 0)
		{
			switch (EventParamD[0])
			{
			case 1:
			{
				EGamePlayTagMatchType matchType = ((EventParamD.Count > 1) ? ((EGamePlayTagMatchType)EventParamD[1]) : EGamePlayTagMatchType.HasAny);
				GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
				obj.Initialize(EventParamD.Count - 2);
				for (int j = 2; j < EventParamD.Count; j++)
				{
					obj.AddTag(_world, EventParamD[j]);
				}
				GamePlayTagContainerCfg obj2 = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
				if (causeDamageCommandArgs.CurApplyDamageInfo.DamageTags != null)
				{
					obj2.Initialize(causeDamageCommandArgs.CurApplyDamageInfo.DamageTags.Count);
					for (int k = 0; k < causeDamageCommandArgs.CurApplyDamageInfo.DamageTags?.Count; k++)
					{
						obj2.AddTag(_world, causeDamageCommandArgs.CurApplyDamageInfo.DamageTags[k]);
					}
				}
				bool flag = obj2.HasTagByMatchType(_world, obj, matchType);
				CommonObjectPool.Instance().RecycleToPool(ref obj2);
				CommonObjectPool.Instance().RecycleToPool(ref obj);
				if (!flag)
				{
					return false;
				}
				break;
			}
			case 0:
			{
				List<int> list = CollectionPool<List<int>, int>.Get();
				list.Clear();
				for (int i = 1; i < EventParamD.Count; i++)
				{
					list.Add(EventParamD[i]);
				}
				int damageWay = (int)causeDamageCommandArgs.CurApplyDamageInfo.DamageWay;
				if (list.Count > 0 && !list.Contains(damageWay))
				{
					CollectionPool<List<int>, int>.Release(list);
					return false;
				}
				CollectionPool<List<int>, int>.Release(list);
				break;
			}
			}
		}
		return true;
	}
}
