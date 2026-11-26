using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Or For Value", 0)]
[Color("FFFFFF")]
[Category("世界/通用/工具/数学")]
[Description("只要满足其中一个的需求为True的情况下就可以通过")]
public class OrForValue : WorldFlowNode
{
	[GatherPortsCallback]
	[MinValue(2)]
	[DelayedField]
	public int inputCount = 2;

	[Name("反向获取", 0)]
	public bool isOpposite;

	private List<ValueInput<bool>> inputs;

	protected override void RegisterPorts()
	{
		if (inputs == null)
		{
			inputs = new List<ValueInput<bool>>(inputCount);
		}
		else
		{
			inputs.Clear();
		}
		for (int i = 0; i < inputCount; i++)
		{
			inputs.Add(AddValueInput<bool>(i.ToString()));
		}
		AddValueOutput("Value", Invoke);
	}

	private bool Invoke()
	{
		int i = 0;
		for (int count = inputs.Count; i < count; i++)
		{
			if (inputs.get_Item(i).GetValue())
			{
				if (!isOpposite)
				{
					return true;
				}
				return false;
			}
		}
		if (!isOpposite)
		{
			return false;
		}
		return true;
	}
}
