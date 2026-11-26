using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Utility")]
[Name("XMind节点-自由", -100)]
[Description("仅用于绘制，没有任何实际功能")]
[HasRefreshButton]
public class XMindMultiConnection : FlowNode
{
	[GatherPortsCallback]
	public int InCount;

	[DelayedField]
	[SerializeField]
	[ExposeField]
	private List<string> _InPortNames = new List<string> { "IN_1", "IN_2" };

	[GatherPortsCallback]
	public int OutCount;

	[DelayedField]
	[SerializeField]
	[ExposeField]
	private List<string> _OutPortNames = new List<string> { "OUT_1", "OUT_2" };

	private Color color;

	protected override void RegisterPorts()
	{
		List<ValueInput<object>> list = new List<ValueInput<object>>();
		for (int i = 0; i < InCount; i++)
		{
			if (i >= _InPortNames.Count)
			{
				_InPortNames.Add($"IN_{i}");
			}
			list.Add(AddValueInput<object>(_InPortNames.get_Item(i), i.ToString()));
		}
		_InPortNames.RemoveRange(InCount, _InPortNames.Count - InCount);
		List<ValueOutput<object>> list2 = new List<ValueOutput<object>>();
		for (int j = 0; j < OutCount; j++)
		{
			if (j >= _OutPortNames.Count)
			{
				_OutPortNames.Add($"IN_{j}");
			}
			list2.Add(AddValueOutput(_OutPortNames.get_Item(j), j.ToString(), () => (object)null));
		}
		_OutPortNames.RemoveRange(OutCount, _OutPortNames.Count - OutCount);
	}
}
