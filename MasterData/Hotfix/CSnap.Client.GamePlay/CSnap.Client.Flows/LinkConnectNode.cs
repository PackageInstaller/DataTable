using FlowCanvas.Nodes;

namespace CSnap.Client.Flows;

public class LinkConnectNode : FlowControlNode
{
	protected bool pass;

	public bool Pass
	{
		get
		{
			return pass;
		}
		set
		{
			pass = value;
		}
	}

	protected override void RegisterPorts()
	{
	}

	public void RemoveConnect()
	{
		for (int num = inConnections.Count - 1; num >= 0; num--)
		{
			if (inConnections.get_Item(num).sourceNode is LinkConnectNode)
			{
				((LinkConnectNode)inConnections.get_Item(num).sourceNode).RemoveConnect();
			}
			for (int num2 = inConnections.get_Item(num).sourceNode.outConnections.Count - 1; num2 >= 0; num2--)
			{
				if (inConnections.get_Item(num).sourceNode.outConnections.get_Item(num2).sourceNode == inConnections.get_Item(num).sourceNode && inConnections.get_Item(num).sourceNode.outConnections.get_Item(num2).targetNode == inConnections.get_Item(num).targetNode)
				{
					inConnections.get_Item(num).sourceNode.outConnections.get_Item(num2).OnDestroy();
					inConnections.get_Item(num).sourceNode.outConnections.RemoveAt(num2);
				}
			}
			inConnections.get_Item(num).OnDestroy();
			inConnections.RemoveAt(num);
		}
	}
}
