using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("And For Int Value", 0)]
[Color("FFFFFF")]
[Category("世界/通用/工具/数学")]
[Description("只有所有的值都相等的情况下才能进行")]
public class AndForIntValue : WorldFlowNode
{
	[GatherPortsCallback]
	[MinValue(2)]
	[DelayedField]
	public int inputCount = 2;

	private List<ValueInput<int>> inputs;

	protected override void RegisterPorts()
	{
		if (inputs == null)
		{
			inputs = new List<ValueInput<int>>(inputCount);
		}
		else
		{
			inputs.Clear();
		}
		for (int i = 0; i < inputCount; i++)
		{
			inputs.Add(AddValueInput<int>(i.ToString()));
		}
		AddValueOutput("Value", Invoke);
	}

	private bool Invoke()
	{
		if (inputs.Count == 0)
		{
			return false;
		}
		int value = inputs.get_Item(0).GetValue();
		int i = 1;
		for (int count = inputs.Count; i < count; i++)
		{
			if (inputs.get_Item(i).GetValue() != value)
			{
				return false;
			}
		}
		return true;
	}
}
