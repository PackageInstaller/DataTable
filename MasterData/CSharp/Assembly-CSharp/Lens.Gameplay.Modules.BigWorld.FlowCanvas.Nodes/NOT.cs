using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Boolean")]
[Description("Inverts the input")]
public class NOT : PureFunctionNode<bool, bool>
{
	public override bool Invoke(bool value)
	{
		return !value;
	}
}
