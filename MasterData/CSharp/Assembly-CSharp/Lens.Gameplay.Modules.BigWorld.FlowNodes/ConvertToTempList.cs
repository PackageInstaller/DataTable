using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("组合成List", 0)]
[Category("世界/通用/工具/集合")]
[Description("输出一个List<T>")]
public class ConvertToTempList : WorldFlowNode
{
	private List<ValueInput<int>> intParams;

	private List<ValueInput<long>> longParams;

	private List<ValueInput<float>> floatParams;

	private List<ValueInput<double>> doubleParams;

	private List<ValueInput<string>> stringParams;

	private List<ValueInput<char>> charParams;

	private List<ValueInput<List<int>>> listIntParams;

	[Name("传递类型", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public EOutPutType eOutType;

	[Name("扩建列表总数", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public int creatCount;

	protected override void RegisterPorts()
	{
		switch (eOutType)
		{
		case EOutPutType.Int32:
			intParams = ((intParams == null) ? new List<ValueInput<int>>() : intParams);
			CreatPorts(intParams);
			AddValueOutput("Values", () => GetList(intParams));
			break;
		case EOutPutType.Int64:
			longParams = ((longParams == null) ? new List<ValueInput<long>>() : longParams);
			CreatPorts(longParams);
			AddValueOutput("Values", () => GetList(longParams));
			break;
		case EOutPutType.Double:
			doubleParams = ((doubleParams == null) ? new List<ValueInput<double>>() : doubleParams);
			CreatPorts(doubleParams);
			AddValueOutput("Values", () => GetList(doubleParams));
			break;
		case EOutPutType.Float:
			floatParams = ((floatParams == null) ? new List<ValueInput<float>>() : floatParams);
			CreatPorts(floatParams);
			AddValueOutput("Values", () => GetList(floatParams));
			break;
		case EOutPutType.String:
			stringParams = ((stringParams == null) ? new List<ValueInput<string>>() : stringParams);
			CreatPorts(stringParams);
			AddValueOutput("Values", () => GetList(stringParams));
			break;
		case EOutPutType.Char:
			charParams = ((charParams == null) ? new List<ValueInput<char>>() : charParams);
			CreatPorts(charParams);
			AddValueOutput("Values", () => GetList(charParams));
			break;
		case EOutPutType.ListInt:
			listIntParams = ((listIntParams == null) ? new List<ValueInput<List<int>>>() : listIntParams);
			CreatPorts(listIntParams);
			AddValueOutput("Values", () => GetList(listIntParams));
			break;
		}
	}

	private void CreatPorts<T>(List<ValueInput<T>> inputList)
	{
		inputList.Clear();
		for (int i = 0; i < creatCount; i++)
		{
			if (inputList.Count <= 0 || inputList.Count <= i)
			{
				string iD = $"{eOutType.ToString()}Param{i}";
				inputList.Add(AddValueInput<T>(iD, iD));
			}
		}
	}

	public List<T> GetList<T>(List<ValueInput<T>> result)
	{
		if (result == null)
		{
			return null;
		}
		List<T> list = new List<T>();
		for (int i = 0; i < result.Count; i++)
		{
			list.Add(result.get_Item(i).GetValue());
		}
		return list;
	}
}
