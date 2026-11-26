using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class FlowProfile : ScriptableObject
{
	public List<FlowSetting> flowSettings;

	private Dictionary<EFlowType, BaseFlow> _flowCache = new Dictionary<EFlowType, BaseFlow>();

	public BaseFlow GetFlow(EFlowType flowType)
	{
		if (_flowCache.TryGetValue(flowType, out var value))
		{
			return value;
		}
		FlowSetting setting = flowSettings.Find((FlowSetting x) => x.flowType == flowType);
		if (!FlowDefine.flowTypeDict.TryGetValue(flowType, out var value2))
		{
			value2 = typeof(BaseFlow);
		}
		value = Activator.CreateInstance(value2) as BaseFlow;
		value.InitSetting(setting);
		return value;
	}
}
