using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class CFSMCondition : IReusableClass
{
	private List<BaseConditionFunc> logicFuncs = new List<BaseConditionFunc>();

	public uint MaxStore => 290u;

	public int id { get; private set; }

	public int nextStateId { get; private set; }

	public void Init(ConfigurableFSM fsm, string fsmName, CFSMConditionCfg cfgCondition)
	{
		id = cfgCondition.id;
		nextStateId = cfgCondition.nextStateId;
		foreach (CFSMConditionPartCfg part in cfgCondition.parts)
		{
			BaseConditionFunc item = CreateConditionFunc(fsm, fsmName, part);
			logicFuncs.Add(item);
		}
	}

	private BaseConditionFunc CreateConditionFunc(ConfigurableFSM fsm, string fsmName, CFSMConditionPartCfg cfgPart)
	{
		BaseConditionFunc baseConditionFunc = ((!cfgPart.isPublic) ? Singleton<CFStateMachineManager>.Instance.blackboard.CreateConditionFunc(fsmName, cfgPart.funcName) : Singleton<CFStateMachineManager>.Instance.blackboard.CreateCommonConditionFunc(cfgPart.funcName));
		baseConditionFunc.Init(fsm, cfgPart);
		return baseConditionFunc;
	}

	public bool Check()
	{
		bool flag = true;
		for (int i = 0; i < logicFuncs.Count; i++)
		{
			BaseConditionFunc baseConditionFunc = logicFuncs.get_Item(i);
			switch (baseConditionFunc.prevLogicOperation)
			{
			case LogicOperation.None:
				flag = baseConditionFunc.Check();
				break;
			case LogicOperation.And:
				flag = flag && baseConditionFunc.Check();
				break;
			case LogicOperation.Or:
				flag = flag || baseConditionFunc.Check();
				break;
			}
		}
		return flag;
	}

	public void OnReset()
	{
		id = 0;
		foreach (BaseConditionFunc logicFunc in logicFuncs)
		{
			ClassPool.PutAutoType(logicFunc);
		}
		logicFuncs.Clear();
		nextStateId = 0;
	}
}
