using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
[Description("Set a blackboard float variable at random between min and max value")]
public class SetFloatRandom : ActionTask
{
	public BBParameter<float> minValue;

	public BBParameter<float> maxValue;

	[BlackboardOnly]
	public BBParameter<float> floatVariable;

	protected override string info => "Set " + floatVariable?.ToString() + " Random(" + minValue?.ToString() + ", " + maxValue?.ToString() + ")";

	protected override void OnExecute()
	{
		floatVariable.value = Random.Range(minValue.value, maxValue.value);
		EndAction();
	}
}
