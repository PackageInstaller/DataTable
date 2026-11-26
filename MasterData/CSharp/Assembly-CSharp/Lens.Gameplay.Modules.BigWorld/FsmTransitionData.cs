using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class FsmTransitionData : FsmBaseData
{
	public long fromStateId;

	public long toStateId;

	public List<FsmConditionData> condition;

	public List<FsmAnimConditionData> animCondition;

	public float transitionDuration;

	public bool enableTransition;

	public bool ignoreAnimationEventCheck;

	public long lagTime;

	public AnimationCurve velocityWeightCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	public static FsmTransitionData New(NewFsmConfig fsmConfig)
	{
		return new FsmTransitionData
		{
			id = FsmBaseData.GenId(),
			condition = new List<FsmConditionData>(),
			animCondition = new List<FsmAnimConditionData>()
		};
	}

	public override FsmBaseData Paste(NewFsmConfig fsmConfig, long parent)
	{
		FsmTransitionData fsmTransitionData = New(fsmConfig);
		fsmTransitionData.toStateId = toStateId;
		fsmTransitionData.fromStateId = fromStateId;
		fsmTransitionData.lagTime = lagTime;
		fsmTransitionData.ignoreAnimationEventCheck = ignoreAnimationEventCheck;
		fsmTransitionData.condition = new List<FsmConditionData>(condition.Count);
		fsmTransitionData.animCondition = new List<FsmAnimConditionData>(animCondition.Count);
		foreach (FsmConditionData item in condition)
		{
			fsmTransitionData.condition.Add(item.Copy());
		}
		foreach (FsmAnimConditionData item2 in animCondition)
		{
			fsmTransitionData.animCondition.Add(item2.Copy());
		}
		fsmConfig.transitions.Add(fsmTransitionData);
		return fsmTransitionData;
	}

	public void CopyTo(FsmTransitionData transitionData)
	{
		transitionData.ignoreAnimationEventCheck = ignoreAnimationEventCheck;
		transitionData.condition.Clear();
		transitionData.animCondition.Clear();
		foreach (FsmConditionData item in condition)
		{
			transitionData.condition.Add(item.Copy());
		}
		foreach (FsmAnimConditionData item2 in animCondition)
		{
			transitionData.animCondition.Add(item2.Copy());
		}
	}

	public override void Delete(NewFsmConfig fsmConfig)
	{
		fsmConfig.GetFsmAllStateData(fromStateId)?.transitionIds.Remove(id);
		fsmConfig.transitions.Remove(this);
	}

	public BaseConditionData GetConditionData(int listIndex)
	{
		foreach (FsmConditionData item in condition)
		{
			if (item.listIndex == listIndex)
			{
				return item;
			}
		}
		foreach (FsmAnimConditionData item2 in animCondition)
		{
			if (item2.listIndex == listIndex)
			{
				return item2;
			}
		}
		return null;
	}
}
