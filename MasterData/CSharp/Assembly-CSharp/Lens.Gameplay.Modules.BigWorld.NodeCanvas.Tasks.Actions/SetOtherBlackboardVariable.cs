using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
[Description("Use this to set a variable on any blackboard by overriding the agent")]
public class SetOtherBlackboardVariable : ActionTask<Blackboard>
{
	[RequiredField]
	public BBParameter<string> targetVariableName;

	public BBObjectParameter newValue;

	protected override string info => string.Format("<b>{0}</b> = {1}", targetVariableName.ToString(), (newValue != null) ? newValue.ToString() : "");

	protected override void OnExecute()
	{
		agent.SetVariableValue(targetVariableName.value, newValue.value);
		EndAction();
	}
}
