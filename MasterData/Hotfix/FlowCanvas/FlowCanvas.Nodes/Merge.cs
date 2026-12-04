using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Description("Utility node to merge the flow. It's exactly the same as connecting multiple Flow outputs to the same Flow input.")]
[Name("Merge", 89)]
public class Merge : FlowControlNode
{
	[SerializeField]
	[ExposeField]
	[MinValue(2)]
	[DelayedField]
	[GatherPortsCallback]
	private int _portCount = 4;

	protected override void RegisterPorts()
	{
		FlowOutput flowOutput = AddFlowOutput("Out");
		for (int i = 0; i < _portCount; i++)
		{
			AddFlowInput(i.ToString(), flowOutput.Call);
		}
	}
}
