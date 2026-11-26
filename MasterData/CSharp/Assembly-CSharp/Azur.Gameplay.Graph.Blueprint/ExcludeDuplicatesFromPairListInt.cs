using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("两个整数列表去重", 0)]
[Category("WorldNodes/Functions/WorldRandomEvt")]
[Description("两个整数列表中元素去重，从较多元素的列表中移除重复元素（较少元素一侧保留")]
public class ExcludeDuplicatesFromPairListInt : WorldFlowNode
{
	[Name("整数列表1", 0)]
	[BlackboardOnly]
	public BBParameter<List<int>> intList1;

	[Name("整数列表2", 0)]
	[BlackboardOnly]
	public BBParameter<List<int>> intList2;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow f)
	{
		List<int> value = intList1.value;
		List<int> value2 = intList2.value;
		int count = value.Count;
		int count2 = value2.Count;
		if (count > count2)
		{
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				int num2 = value.get_Item(i);
				if (!value2.Contains(num2))
				{
					value.set_Item(num, num2);
					num++;
				}
			}
			value.RemoveRange(num, count - num);
		}
		else
		{
			int num3 = 0;
			for (int j = 0; j < count2; j++)
			{
				int num4 = value2.get_Item(j);
				if (!value.Contains(num4))
				{
					value2.set_Item(num3, num4);
					num3++;
				}
			}
			value2.RemoveRange(num3, count2 - num3);
		}
		m_Out.Call(f);
	}
}
