using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("On Enable", 9)]
[Category("Events/Graph")]
[Description("Called whenever the Graph is enabled.")]
[ExecutionPriority(9)]
public class EnableEvent : EventNode
{
	private FlowOutput enable;

	public override void OnPostGraphStarted()
	{
		try
		{
			enable.Call(default);
		}
		catch (Exception ex)
		{
			MJLog.LogError("unitId为{0}的蓝图:{1} 触发OnEnable节点时发生异常,节点id:{2},详情请看下一条", graph?.unitId, graph?.name, ID, ELogModule.Graph);
			MJLog.LogException(ex, ELogModule.Graph);
		}
	}

	protected override void RegisterPorts()
	{
		enable = AddFlowOutput("Out");
	}
}
