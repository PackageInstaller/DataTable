using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
[Description("Use this to get a variable on any blackboard by overriding the agent")]
public class GetOtherBlackboardVariable : ActionTask<Blackboard>
{
	[RequiredField]
	public BBParameter<string> targetVariableName;

	[BlackboardOnly]
	public BBObjectParameter saveAs;

	protected override string info => $"{saveAs} = {targetVariableName}";

	protected override void OnExecute()
	{
		Variable variable = agent.GetVariable(targetVariableName.value);
		if (variable == null)
		{
			EndAction(success: false);
			return;
		}
		saveAs.value = variable.value;
		EndAction(success: true);
	}
}
