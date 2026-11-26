using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class TriggerData
{
	public enum ConditionConnectionOperator
	{
		And,
		Or
	}

	public MyVector3 position;

	public MyVector3 rotation;

	public int triggerLimits;

	public List<TriggerEffectParams> effectParams;

	public List<TriggerConditionParams> conditionParams;
}
