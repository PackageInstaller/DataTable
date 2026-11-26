using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Max", 0)]
[Color("FFFFFF")]
[Category("世界/通用/工具/数学")]
public class Max : WorldFlowNode
{
	[GatherPortsCallback]
	[MinValue(2)]
	[DelayedField]
	public int inputCount = 2;

	[Name("传递类型", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public EInPutType eOutType;

	private List<ValueInput<int>> intParams;

	private List<ValueInput<long>> longParams;

	private List<ValueInput<float>> floatParams;

	private List<ValueInput<double>> doubleParams;

	protected override void RegisterPorts()
	{
		switch (eOutType)
		{
		case EInPutType.Int32:
			intParams = ((intParams == null) ? new List<ValueInput<int>>() : intParams);
			CreatPorts(intParams);
			AddValueOutput("Max", () => GetMaxValue(intParams, int.MinValue));
			break;
		case EInPutType.Int64:
			longParams = ((longParams == null) ? new List<ValueInput<long>>() : longParams);
			CreatPorts(longParams);
			AddValueOutput("Max", () => GetMaxValue(longParams, long.MinValue));
			break;
		case EInPutType.Double:
			doubleParams = ((doubleParams == null) ? new List<ValueInput<double>>() : doubleParams);
			CreatPorts(doubleParams);
			AddValueOutput("Max", () => GetMaxValue(doubleParams, double.MinValue));
			break;
		case EInPutType.Float:
			floatParams = ((floatParams == null) ? new List<ValueInput<float>>() : floatParams);
			CreatPorts(floatParams);
			AddValueOutput("Max", () => GetMaxValue(floatParams, float.MinValue));
			break;
		}
	}

	private void CreatPorts<T>(List<ValueInput<T>> inputList)
	{
		inputList.Clear();
		for (int i = 0; i < inputCount; i++)
		{
			if (inputList.Count <= 0 || inputList.Count <= i)
			{
				string text = i.ToString();
				inputList.Add(AddValueInput<T>(text));
			}
		}
	}

	private T GetMaxValue<T>(List<ValueInput<T>> inputList, in T minValue) where T : IComparable<T>
	{
		T val = minValue;
		int i = 0;
		for (int count = inputList.Count; i < count; i++)
		{
			T value = inputList.SafeGetData(i).value;
			if (value.CompareTo(val) >= 0)
			{
				val = value;
			}
		}
		return val;
	}
}
