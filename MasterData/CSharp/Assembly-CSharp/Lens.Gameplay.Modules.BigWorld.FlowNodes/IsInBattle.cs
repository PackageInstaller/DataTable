using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("IsInBattle", 0)]
[Category("Variables")]
[Description("IsInBattle")]
[ContextDefinedOutputs(new Type[] { typeof(bool) })]
[ContextDefinedInputs(new Type[] { typeof(bool) })]
public class IsInBattle : FlowNode
{
	private ValueOutput<bool> output;

	protected override void RegisterPorts()
	{
		output = AddValueOutput("Value", () => BattleManager.IsInBattle(entity));
	}
}
