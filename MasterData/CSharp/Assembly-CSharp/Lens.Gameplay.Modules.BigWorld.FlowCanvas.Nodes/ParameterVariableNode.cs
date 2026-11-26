using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

public abstract class ParameterVariableNode : FlowNode
{
	public abstract BBParameter parameter { get; }
}
