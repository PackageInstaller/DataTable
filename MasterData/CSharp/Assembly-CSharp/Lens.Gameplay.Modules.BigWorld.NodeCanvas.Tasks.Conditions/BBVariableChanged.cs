using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Name("On Variable Changed", 0)]
[Category("✫ Blackboard")]
public class BBVariableChanged : ConditionTask
{
	[BlackboardOnly]
	public BBObjectParameter targetVariable;

	protected override string info => targetVariable?.ToString() + " Changed.";

	protected override string OnInit()
	{
		if (targetVariable.isNone)
		{
			return "Blackboard Variable not set.";
		}
		return null;
	}

	protected override void OnEnable()
	{
		targetVariable.varRef.onValueChanged += OnValueChanged;
	}

	protected override void OnDisable()
	{
		targetVariable.varRef.onValueChanged -= OnValueChanged;
	}

	protected override bool OnCheck()
	{
		return false;
	}

	private void OnValueChanged(object varValue)
	{
		YieldReturn(value: true);
	}
}
