using System.Collections.Generic;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Description("Split the Flow in multiple directions. Calls all outputs in the same frame but in order")]
[Name("Split", 90)]
public class Split : FlowControlNode
{
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(2)]
	[DelayedField]
	private int _portCount = 4;

	private Flow mInputFlow;

	private List<FlowOutput> mOutputList = new List<FlowOutput>();

	protected override void RegisterPorts()
	{
		AddFlowInput("In", PointerIn, "Input");
		InitOutputList();
	}

	private void InitOutputList()
	{
		for (int i = 0; i < _portCount; i++)
		{
			mOutputList.Add(AddFlowOutput(i.ToString()));
		}
	}

	private void PointerIn(Flow f)
	{
		mInputFlow = f;
		for (int i = 0; i < _portCount; i++)
		{
			mOutputList.get_Item(i).Call(f);
		}
	}

	public Node GetInputSourceNode()
	{
		if (inConnections.Count == 0)
		{
			return null;
		}
		return inConnections.get_Item(0).sourceNode;
	}
}
