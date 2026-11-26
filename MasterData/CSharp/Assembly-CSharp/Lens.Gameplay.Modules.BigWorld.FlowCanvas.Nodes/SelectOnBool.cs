using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[ExposeAsDefinition]
[Category("Flow Controllers/Selectors")]
[Description("Select a Result value out of the two input cases provided, based on a boolean Condition")]
public class SelectOnBool<T> : FlowControlNode
{
	private ValueInput<bool> condition;

	private ValueInput<T> isTrue;

	private ValueInput<T> isFalse;

	private ValueOutput<T> result;

	protected override void RegisterPorts()
	{
		condition = AddValueInput<bool>("Condition");
		isTrue = AddValueInput<T>("Is True", "True");
		isFalse = AddValueInput<T>("Is False", "False");
		result = AddValueOutput("Result", "Value", () => (!condition.value) ? isFalse.value : isTrue.value);
	}
}
