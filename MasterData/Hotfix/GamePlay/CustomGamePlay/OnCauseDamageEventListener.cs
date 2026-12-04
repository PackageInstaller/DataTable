using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.ECauseDamage)]
public class OnCauseDamageEventListener : PassiveEventListenerBase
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
		if (!(args is OnCauseDamageCommandArgs onCauseDamageCommandArgs))
		{
			return false;
		}
		if (onCauseDamageCommandArgs.CurApplyDamageInfo == null)
		{
			return false;
		}
		if (!CheckParamC(operationID, skillInfo, selfID, senderID, onCauseDamageCommandArgs))
		{
			return false;
		}
		List<int> eventParamD = EventParamD;
		if (_world.GetEntity(senderID) != null && eventParamD.Count > 0 && !_world.GetEntity(senderID).HasAnyTags(eventParamD))
		{
			return false;
		}
		if (!CheckNum(operationID, skillInfo, selfID, senderID, onCauseDamageCommandArgs))
		{
			return false;
		}
		return true;
	}

	private bool CheckParamC(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, OnCauseDamageCommandArgs causeDamageCommandArgs)
	{
		if (EventParamC != null && EventParamC.Count > 0)
		{
			switch (EventParamC[0])
			{
			case 1:
			{
				EGamePlayTagMatchType matchType = ((EventParamC.Count > 1) ? ((EGamePlayTagMatchType)EventParamC[1]) : EGamePlayTagMatchType.HasAny);
				GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
				obj.Initialize(EventParamC.Count - 2);
				for (int j = 2; j < EventParamC.Count; j++)
				{
					obj.AddTag(_world, EventParamC[j]);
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
				for (int i = 1; i < EventParamC.Count; i++)
				{
					list.Add(EventParamC[i]);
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

	private bool CheckNum(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, OnCauseDamageCommandArgs args)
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
}
