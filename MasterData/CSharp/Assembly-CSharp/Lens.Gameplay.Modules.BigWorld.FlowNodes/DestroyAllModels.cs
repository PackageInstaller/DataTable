using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Functions/模型")]
[Name("隐藏所有模型", 0)]
[Description("立刻隐藏该单位身上的所有模型")]
public class DestroyAllModels : FlowNode
{
	private FlowOutput then;

	protected override void RegisterPorts()
	{
		then = AddFlowOutput(" ");
		AddFlowInput(" ", Begin);
	}

	private void Begin(Flow f)
	{
		aliveEntity.model.agentProxy.Get<RenderBevAgent>().ApplyLayerIndex(13, ERenderLayer.DestroyNode);
		then.Call(f);
	}
}
