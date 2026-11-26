using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Name("Set Integer Random", 0)]
[Category("✫ Blackboard")]
[Description("Set a blackboard integer variable at random between min and max value")]
public class SetIntRandom : ActionTask
{
	public BBParameter<int> minValue;

	public BBParameter<int> maxValue;

	[BlackboardOnly]
	public BBParameter<int> intVariable;

	protected override string info => "Set " + intVariable?.ToString() + " Random(" + minValue?.ToString() + ", " + maxValue?.ToString() + ")";

	protected override void OnExecute()
	{
		intVariable.value = Random.Range(minValue.value, maxValue.value + 1);
		EndAction();
	}
}
