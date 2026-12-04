using System;
using FlowCanvas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("任意事件满足的判断节点", 0)]
[Category("服务端/拓展节点")]
[Description("Any Event is Execute Finish")]
[ContextDefinedInputs(new Type[] { typeof(bool) })]
public class AnyEventPassNode : LinkConnectNode
{
	private bool PassResult;

	protected override void RegisterPorts()
	{
		FlowOutput caseTrue = AddFlowOutput("True");
		FlowOutput caseFalse = AddFlowOutput("False");
		FlowOutput caseThen = AddFlowOutput("Then");
		AddFlowInput("In", (Flow f) =>
		{
			bool flag = false;
			foreach (Connection inConnection in inConnections)
			{
				if (!(inConnection.sourceNode is EventNode_Custom))
				{
					flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
				}
			}
			Pass = flag;
			if (!PassResult)
			{
				if (Pass)
				{
					PassResult = true;
				}
				f.Call(Pass ? caseTrue : caseFalse);
				f.Call(caseThen);
			}
		});
	}
}
