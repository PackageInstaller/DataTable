using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Min", 0)]
[Color("FFFFFF")]
[Category("世界/通用/工具/数学")]
public class Min : WorldFlowNode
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
			AddValueOutput("Min", () => GetMinValue(intParams, int.MaxValue));
			break;
		case EInPutType.Int64:
			longParams = ((longParams == null) ? new List<ValueInput<long>>() : longParams);
			CreatPorts(longParams);
			AddValueOutput("Min", () => GetMinValue(longParams, long.MaxValue));
			break;
		case EInPutType.Double:
			doubleParams = ((doubleParams == null) ? new List<ValueInput<double>>() : doubleParams);
			CreatPorts(doubleParams);
			AddValueOutput("Min", () => GetMinValue(doubleParams, double.MaxValue));
			break;
		case EInPutType.Float:
			floatParams = ((floatParams == null) ? new List<ValueInput<float>>() : floatParams);
			CreatPorts(floatParams);
			AddValueOutput("Min", () => GetMinValue(floatParams, float.MaxValue));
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

	private T GetMinValue<T>(List<ValueInput<T>> inputList, in T maxValue) where T : IComparable<T>
	{
		T val = maxValue;
		int i = 0;
		for (int count = inputList.Count; i < count; i++)
		{
			T value = inputList.SafeGetData(i).value;
			if (value.CompareTo(val) <= 0)
			{
				val = value;
			}
		}
		return val;
	}
}
