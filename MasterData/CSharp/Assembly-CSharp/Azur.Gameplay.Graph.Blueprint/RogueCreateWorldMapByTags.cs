using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通过tags创建worldMap(肉鸽)", 0)]
[Category("世界/肉鸽")]
[Description("通过tags筛选创建的worldMap")]
public class RogueCreateWorldMapByTags : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		ValueInput<List<int>> tags = AddValueInput<List<int>>("筛选标签列表");
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			if (tags != null && tags.value.Count > 0)
			{
				AzurWorld.GraphOwnerMgr.GraphDispatch(graph.Rid, EGraphSendEventType.CreateWorldMapObjects, VarList.Get() < tags.value);
				status = Status.Success;
				o.Call(f);
			}
			else
			{
				status = Status.Failure;
				o.Call(f);
			}
		});
	}
}
