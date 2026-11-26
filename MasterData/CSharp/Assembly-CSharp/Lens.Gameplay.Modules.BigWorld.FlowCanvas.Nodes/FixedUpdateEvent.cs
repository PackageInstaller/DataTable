using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("On Fixed Update", 5)]
[Category("Events/Graph")]
[Description("Called every fixed framerate frame, which should be used when dealing with Physics")]
[ExecutionPriority(5)]
public class FixedUpdateEvent : EventNode
{
	private FlowOutput fixedUpdate;

	protected override void RegisterPorts()
	{
		fixedUpdate = AddFlowOutput("Out");
	}

	public override void OnGraphStarted()
	{
		GraphManager.AddUpdateCall(GraphManager.UpdateMode.FixedUpdate, FixedUpdate);
	}

	public override void OnGraphStoped()
	{
		GraphManager.RemoveUpdateCall(GraphManager.UpdateMode.FixedUpdate, FixedUpdate);
	}

	private void FixedUpdate()
	{
		fixedUpdate.Call(default);
	}
}
