using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导客户端断线分流", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_SplitDisconnect : FlowControlNode
{
	protected FlowInput mInput;

	protected FlowOutput mOutput;

	protected FlowOutput mNoDisconnectOutput;

	protected Flow mInputFlow;

	protected override void RegisterPorts()
	{
		mInput = AddFlowInput("输入", PointerIn, "In");
		mOutput = AddFlowOutput("必定触发", "Out");
		mNoDisconnectOutput = AddFlowOutput("断线不触发", "NoDisconnect");
	}

	private void PointerIn(Flow f)
	{
		mInputFlow = f;
		mOutput.Call(f);
		mNoDisconnectOutput.Call(f);
	}
}
