using System;
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class ConditionPrototypeComponent : BaseComponent
{
	public Dictionary<int, IConditionCheckBase> ConditionCheckPrototypeDict = new Dictionary<int, IConditionCheckBase>();

	public Dictionary<int, IConditionCheckBase> PassiveSkillConditionCheckPrototypeDict_A = new Dictionary<int, IConditionCheckBase>();

	public Dictionary<int, IConditionCheckBase> PassiveSkillConditionCheckPrototypeDict_B = new Dictionary<int, IConditionCheckBase>();

	public Dictionary<EConditionCheckType, Type> ConditionCheckTypeToClass = new Dictionary<EConditionCheckType, Type>();

	public override void OnReset()
	{
		ResetDict(ConditionCheckPrototypeDict);
		ResetDict(PassiveSkillConditionCheckPrototypeDict_A);
		ResetDict(PassiveSkillConditionCheckPrototypeDict_B);
		ConditionCheckTypeToClass.Clear();
	}

	private void ResetDict(Dictionary<int, IConditionCheckBase> dict)
	{
		foreach (var (key, _) in dict)
		{
			IResetable obj = dict[key] as IResetable;
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		dict.Clear();
	}
}
