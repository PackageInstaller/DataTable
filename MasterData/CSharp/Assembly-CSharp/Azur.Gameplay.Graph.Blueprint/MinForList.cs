using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("MinForList", 0)]
[Color("FFFFFF")]
[Category("世界/通用/工具/数学")]
[Description("整列输入比对取最小值")]
public class MinForList : WorldFlowNode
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
			AddValueOutput("Min", () => GetMinValue(intParams.value, int.MinValue));
			break;
		case EInPutType.Int64:
			longParams = CreatPorts<long>();
			AddValueOutput("Min", () => GetMinValue(longParams.value, long.MinValue));
			break;
		case EInPutType.Double:
			doubleParams = CreatPorts<double>();
			AddValueOutput("Min", () => GetMinValue(doubleParams.value, double.MinValue));
			break;
		case EInPutType.Float:
			floatParams = CreatPorts<float>();
			AddValueOutput("Min", () => GetMinValue(floatParams.value, float.MinValue));
			break;
		}
	}

	private ValueInput<List<T>> CreatPorts<T>()
	{
		return AddValueInput<List<T>>("Value List");
	}

	private T GetMinValue<T>(List<T> inputList, in T maxValue) where T : IComparable<T>
	{
		T val = maxValue;
		int i = 0;
		for (int count = inputList.Count; i < count; i++)
		{
			T val2 = inputList.SafeGetData(i);
			if (val2.CompareTo(val) <= 0)
			{
				val = val2;
			}
		}
		return val;
	}
}
