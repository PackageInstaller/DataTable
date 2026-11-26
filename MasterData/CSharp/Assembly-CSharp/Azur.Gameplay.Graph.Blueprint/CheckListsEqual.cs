using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("判断两个list是否一样", 0)]
[Category("世界/副本")]
[Description("判断两个list是否一样")]
public class CheckListsEqual : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		ValueInput<List<int>> list1 = AddValueInput<List<int>>("list1");
		ValueInput<List<int>> list2 = AddValueInput<List<int>>("list2");
		FlowOutput successOut = AddFlowOutput("success");
		FlowOutput failOut = AddFlowOutput("fail");
		AddFlowInput("In", (Flow f) =>
		{
			if (list1 == null)
			{
				failOut.Call(f);
			}
			else if (list2 == null)
			{
				failOut.Call(f);
			}
			else if (list1.value.Count != list2.value.Count)
			{
				failOut.Call(f);
			}
			else
			{
				for (int i = 0; i < list1.value.Count; i++)
				{
					if (!list2.value.Contains(list1.value.get_Item(i)))
					{
						failOut.Call(f);
						return;
					}
				}
				successOut.Call(f);
			}
		});
	}
}
