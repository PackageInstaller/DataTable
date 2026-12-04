using FlowCanvas;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("激活任务", 0)]
[Category("服务端/关卡/关卡Action/任务")]
public class Flow_GeneralEvent_TaskActive : Flow_Condition_Base
{
	[Header("要激活的任务ID")]
	public long MissionIndexID;

	private int MissionDepth = 1;

	private FlowOutput OnChanged_Success;

	private FlowOutput OnChanged_Fail;

	public override string name => $"激活任务ID为{MissionIndexID}";

	protected override void RegisterPorts()
	{
		OnChanged_Success = AddFlowOutput("Success", "Success");
		OnChanged_Fail = AddFlowOutput("Fail", "Fail");
		AddFlowInput("INPUT", Register, "Add");
	}

	private void Register(Flow f)
	{
	}
}
