#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[PassiveEvent(CommandID.EOnPassiveSkillTrigger)]
public class OnPassiveTriggerEventListener : PassiveEventListenerBase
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
		if (!(args is PassiveSkillTriggerCommandArgs passiveSkillTriggerCommandArgs))
		{
			Log.Error($"[OnPassiveTriggerEventListener] {operationID} skill:{skillInfo?.SkillID ?? 0} 监听器参数解析失败，请检查前置逻辑");
			return false;
		}
		PassiveSkillBase passiveSkill = passiveSkillTriggerCommandArgs.PassiveSkill;
		if (passiveSkill == null || passiveSkill.SkillID == 0)
		{
			return false;
		}
		switch (EventParamC[0])
		{
		case 0:
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			for (int j = 1; j < EventParamC.Count; j++)
			{
				list.Add(EventParamC[j]);
			}
			if (!list.Contains(passiveSkill.GetCfg().Id))
			{
				CollectionPool<List<int>, int>.Release(list);
				return false;
			}
			CollectionPool<List<int>, int>.Release(list);
			break;
		}
		case 1:
		{
			int matchType = ((EventParamC.Count >= 1) ? EventParamC[1] : 0);
			GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			obj.Initialize(EventParamC.Count - 2);
			for (int i = 2; i < EventParamC.Count; i++)
			{
				obj.AddTag(_world, EventParamC[i]);
			}
			if (!passiveSkill.GetSkillCfg().PassiveGamePlayTagContainer.HasTagByMatchType(_world, obj, (EGamePlayTagMatchType)matchType))
			{
				CommonObjectPool.Instance().RecycleToPool(ref obj);
				return false;
			}
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			break;
		}
		}
		int num = EventParamD[0];
		if (num == 0 && passiveSkill.GetCarrierId() != skillInfo.GetCarrierId())
		{
			return false;
		}
		if (!_world.GetEntity(passiveSkill.GetCarrierId()).HasTag(num))
		{
			return false;
		}
		return true;
	}
}
