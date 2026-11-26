using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.Dungeon.Runtime.Datas;

namespace Azur.Gameplay.Graph.Blueprint;

[Category("世界/副本")]
public class DungeonChangeStatusNode : WorldFlowNode
{
	public DungeonGraphData.EDungeonGraphStatus EDungeonStatus;

	public int stage;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", (Flow f) =>
		{
			DungeonGraphData.DungeonGraphInternalEventData dungeonGraphInternalEventData = ClassManager.Get<DungeonGraphData.DungeonGraphInternalEventData>();
			dungeonGraphInternalEventData.dungeonStatus = EDungeonStatus;
			dungeonGraphInternalEventData.dungeonStage = stage;
			graph.SendGraphInternalEvent(dungeonGraphInternalEventData);
			ClassManager.Free(dungeonGraphInternalEventData);
		});
	}
}
