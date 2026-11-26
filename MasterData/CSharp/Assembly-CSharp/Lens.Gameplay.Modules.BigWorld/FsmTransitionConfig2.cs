using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class FsmTransitionConfig2
{
	public EFsmStateType stateType;

	public EFsmStateType allowStateType;

	public List<FsmConditionData2> condition;

	public List<AnimConditionData2> animCondition;

	public FsmTransitionConfig2 Copy()
	{
		FsmTransitionConfig2 fsmTransitionConfig = new FsmTransitionConfig2
		{
			stateType = stateType,
			condition = new List<FsmConditionData2>(condition.Count),
			animCondition = new List<AnimConditionData2>(animCondition.Count)
		};
		foreach (FsmConditionData2 item in condition)
		{
			fsmTransitionConfig.condition.Add(item.Copy());
		}
		foreach (AnimConditionData2 item2 in animCondition)
		{
			fsmTransitionConfig.animCondition.Add(item2.Copy());
		}
		return fsmTransitionConfig;
	}
}
