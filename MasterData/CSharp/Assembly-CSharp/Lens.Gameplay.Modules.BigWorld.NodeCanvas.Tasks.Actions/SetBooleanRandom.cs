using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
[Description("Set a blackboard boolean variable at random between min and max value")]
public class SetBooleanRandom : ActionTask
{
	[BlackboardOnly]
	public BBParameter<bool> boolVariable;

	protected override string info => "Set " + boolVariable?.ToString() + " Random";

	protected override void OnExecute()
	{
		boolVariable.value = Random.Range(0, 2) != 0;
		EndAction();
	}
}
