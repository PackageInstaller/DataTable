using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Functions/模型")]
[Name("隐藏模型", 0)]
[Description("立刻隐藏模型")]
public class DestroyModel : FlowNode
{
	private FlowOutput then;

	private ValueInput<IModel> model;

	protected override void RegisterPorts()
	{
		then = AddFlowOutput(" ");
		model = AddValueInput<IModel>("Model");
		AddFlowInput(" ", Begin);
	}

	private void Begin(Flow f)
	{
		if (model.value == null)
		{
			Error("试图隐藏空模型");
		}
		if (aliveEntity.model != null)
		{
			aliveEntity.model.gameObject.SetActive(value: false);
		}
		then.Call(f);
	}
}
