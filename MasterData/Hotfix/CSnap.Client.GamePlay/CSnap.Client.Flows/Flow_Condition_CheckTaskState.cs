using FlowCanvas;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查任务状态", 0)]
[Category("服务端/关卡trigger/任务")]
public class Flow_Condition_CheckTaskState : Flow_Condition_Base
{
	[Header("要检查的任务ID")]
	public long MissionID;

	private FlowOutput OnChanged_Active;

	private FlowOutput OnChanged_Success;

	private FlowOutput OnChanged_Fail;

	public override string name => $"监听任务ID为{MissionID}的状态变化";

	protected override void RegisterPorts()
	{
		OnChanged_Active = AddFlowOutput("Active", "Active");
		OnChanged_Success = AddFlowOutput("Success", "Success");
		OnChanged_Fail = AddFlowOutput("Fail", "Fail");
		mInput = AddFlowInput("INPUT", PointerIn, "In");
		mUnRegister = AddFlowInput("UnRegister", UnRegister, "UnRegister");
	}
}
