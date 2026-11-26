using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("On Late Update", 6)]
[Category("Events/Graph")]
[Description("Called per-frame, but after normal Update")]
[ExecutionPriority(6)]
public class LateUpdateEvent : EventNode
{
	private FlowOutput lateUpdate;

	protected override void RegisterPorts()
	{
		lateUpdate = AddFlowOutput("Out");
	}

	public override void OnGraphStarted()
	{
		GraphManager.AddUpdateCall(GraphManager.UpdateMode.LateUpdate, LateUpdate);
	}

	public override void OnGraphStoped()
	{
		GraphManager.RemoveUpdateCall(GraphManager.UpdateMode.LateUpdate, LateUpdate);
	}

	private void LateUpdate()
	{
		lateUpdate.Call(default);
	}
}
