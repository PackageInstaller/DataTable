using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EOnGetHit)]
public class OnGetHitEventListener : PassiveEventListenerBase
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
		List<int> eventParamD = EventParamD;
		int byIndex = EventParamE.GetByIndex(0);
		if (args is OnGetHitCommandArgs { CurApplyDamageInfo: not null } onGetHitCommandArgs)
		{
			if (EventParamC.Count > 0)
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
					if (onGetHitCommandArgs.CurApplyDamageInfo.DamageTags != null)
					{
						obj2.Initialize(onGetHitCommandArgs.CurApplyDamageInfo.DamageTags.Count);
						for (int k = 0; k < onGetHitCommandArgs.CurApplyDamageInfo.DamageTags?.Count; k++)
						{
							obj2.AddTag(_world, onGetHitCommandArgs.CurApplyDamageInfo.DamageTags[k]);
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
					int damageWay = (int)onGetHitCommandArgs.CurApplyDamageInfo.DamageWay;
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
			if (byIndex != 0)
			{
				bool flag2 = byIndex == 2;
				if (flag2 && !onGetHitCommandArgs.CurApplyDamageInfo.isSameHitGroup)
				{
					return false;
				}
				if (!flag2 && onGetHitCommandArgs.CurApplyDamageInfo.isSameHitGroup)
				{
					return false;
				}
			}
			if (EventParamE.Count >= 3)
			{
				int byIndex2 = EventParamE.GetByIndex(1);
				float b = (float)EventParamE.GetByIndex(2) * 0.001f;
				float a = onGetHitCommandArgs.CurApplyDamageInfo.DamageNum.TotalDamageNum;
				if (!CheckCompareNum(a, b, byIndex2))
				{
					return false;
				}
			}
		}
		if (_world.GetEntity(senderID) != null && eventParamD.Count > 0 && !_world.GetEntity(senderID).HasAnyTags(eventParamD))
		{
			return false;
		}
		return true;
	}
}
