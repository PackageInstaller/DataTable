using FlowCanvas;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Color("C18A1B")]
public class Flow_Decrator_Base : Flow_Condition_Base
{
	protected new FlowInput mInput;

	protected new FlowOutput mOutput;

	protected Flow mInputFlow;

	protected override void RegisterPorts()
	{
		mInput = AddFlowInput("INPUT", OnINPUT, "In");
		mUnRegister = AddFlowInput("RESET", OnRESET, "UnRegister");
		mOutput = AddFlowOutput("OUTPUT", "Out");
	}

	protected virtual void OnINPUT(Flow f)
	{
	}

	protected virtual void OnRESET(Flow f)
	{
	}

	protected virtual void OnOUTPUT()
	{
	}
}
