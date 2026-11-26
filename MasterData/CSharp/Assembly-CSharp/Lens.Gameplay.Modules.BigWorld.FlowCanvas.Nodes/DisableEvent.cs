using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("On Disable", 4)]
[Category("Events/Graph")]
[Description("Called whenever the Graph is Disabled")]
[ExecutionPriority(4)]
public class DisableEvent : EventNode
{
	private FlowOutput disable;

	public override void OnGraphStoped()
	{
		try
		{
			disable.Call(default);
		}
		catch (Exception ex)
		{
			MJLog.LogError("unitId为{0}的蓝图:{1} 触发OnDisable节点时发生异常,节点id:{2},详情请看下一条", graph?.unitId, graph?.name, ID, ELogModule.Graph);
			MJLog.LogException(ex, ELogModule.Graph);
		}
	}

	protected override void RegisterPorts()
	{
		disable = AddFlowOutput("Out");
	}
}
