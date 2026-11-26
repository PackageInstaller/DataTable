using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
public class SampleCurve : ActionTask
{
	[RequiredField]
	public BBParameter<AnimationCurve> curve;

	[SliderField(0, 1)]
	public BBParameter<float> sampleAt;

	[BlackboardOnly]
	public BBParameter<float> saveAs;

	protected override void OnExecute()
	{
		saveAs.value = curve.value.Evaluate(sampleAt.value);
		EndAction();
	}
}
