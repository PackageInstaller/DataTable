using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("组合成List (旧)", 0)]
[Category("世界/通用/工具/集合")]
[Description("输出一个List<int>")]
public class ConvertToList : WorldFlowNode
{
	private ValueOutput<List<int>> output;

	private ValueInput<int> intParam1;

	private ValueInput<int> intParam2;

	private ValueInput<float> floatParam1;

	protected override void RegisterPorts()
	{
		intParam1 = AddValueInput<int>("intParam1", "intParam1");
		intParam2 = AddValueInput<int>("intParam2", "intParam2");
		floatParam1 = AddValueInput<float>("floatParam1", "floatParam1");
		output = AddValueOutput("Value", GetList);
	}

	public List<int> GetList()
	{
		List<int> list = new List<int>();
		if (intParam1 != null)
		{
			list.Add(intParam1.value);
		}
		if (intParam2 != null)
		{
			list.Add(intParam2.value);
		}
		if (floatParam1 != null)
		{
			list.Add((int)floatParam1.value);
		}
		return list;
	}
}
