using FlowCanvas;

namespace CSnap.Client.Flows;

public class Flow_SelfAction_Base : EventNode_Custom
{
	public bool PrintLog;

	protected FlowInput mInput;

	protected FlowOutput mOutput;

	protected int mCurInvokeNum;

	protected override void RegisterPorts()
	{
		mInput = AddFlowInput("", PointerIn, "In");
		mOutput = AddFlowOutput("", "Out");
	}

	protected void PointerIn(Flow f)
	{
	}
}
