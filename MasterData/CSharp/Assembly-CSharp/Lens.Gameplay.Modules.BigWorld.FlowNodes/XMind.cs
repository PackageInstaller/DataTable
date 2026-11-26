using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Utility")]
[Name("XMind节点-Flow", -100)]
[Description("仅用于绘制，没有任何实际功能")]
[HasRefreshButton]
public class XMind : FlowNode
{
	[DelayedField]
	[SerializeField]
	[ExposeField]
	private string[] _InPortNames = new string[2] { "P1", "P2" };

	[DelayedField]
	[SerializeField]
	[ExposeField]
	private string[] _OutPortNames = new string[2] { "P1", "P2" };

	private Color color;

	protected override void RegisterPorts()
	{
		List<FlowInput> list = new List<FlowInput>();
		for (int i = 0; i < _InPortNames.Length; i++)
		{
			if (string.IsNullOrEmpty(_InPortNames[i]))
			{
				_InPortNames[i] = i.ToString();
			}
			list.Add(AddFlowInput(_InPortNames[i], null));
		}
		List<FlowOutput> list2 = new List<FlowOutput>();
		for (int j = 0; j < _OutPortNames.Length; j++)
		{
			if (string.IsNullOrEmpty(_OutPortNames[j]))
			{
				_OutPortNames[j] = j.ToString();
			}
			list2.Add(AddFlowOutput(_OutPortNames[j]));
		}
	}
}
