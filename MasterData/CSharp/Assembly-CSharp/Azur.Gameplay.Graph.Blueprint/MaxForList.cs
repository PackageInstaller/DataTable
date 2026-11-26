using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("MaxForList", 0)]
[Color("FFFFFF")]
[Category("世界/通用/工具/数学")]
[Description("整列输入比对取最大值")]
public class MaxForList : WorldFlowNode
{
	[Name("传递类型", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public EInPutType eOutType;

	private ValueInput<List<int>> intParams;

	private ValueInput<List<long>> longParams;

	private ValueInput<List<float>> floatParams;

	private ValueInput<List<double>> doubleParams;

	protected override void RegisterPorts()
	{
		switch (eOutType)
		{
		case EInPutType.Int32:
			intParams = CreatPorts<int>();
			AddValueOutput("Max", () => GetMaxValue(intParams.value, int.MinValue));
			break;
		case EInPutType.Int64:
			longParams = CreatPorts<long>();
			AddValueOutput("Max", () => GetMaxValue(longParams.value, long.MinValue));
			break;
		case EInPutType.Double:
			doubleParams = CreatPorts<double>();
			AddValueOutput("Max", () => GetMaxValue(doubleParams.value, double.MinValue));
			break;
		case EInPutType.Float:
			floatParams = CreatPorts<float>();
			AddValueOutput("Max", () => GetMaxValue(floatParams.value, float.MinValue));
			break;
		}
	}

	private ValueInput<List<T>> CreatPorts<T>()
	{
		return AddValueInput<List<T>>("Value List");
	}

	private T GetMaxValue<T>(List<T> inputList, in T minValue) where T : IComparable<T>
	{
		T val = minValue;
		int i = 0;
		for (int count = inputList.Count; i < count; i++)
		{
			T val2 = inputList.SafeGetData(i);
			if (val2.CompareTo(val) >= 0)
			{
				val = val2;
			}
		}
		return val;
	}
}
