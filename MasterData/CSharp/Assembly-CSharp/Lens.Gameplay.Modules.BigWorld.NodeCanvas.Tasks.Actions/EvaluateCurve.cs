using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
public class EvaluateCurve : ActionTask
{
	[RequiredField]
	public BBParameter<AnimationCurve> curve;

	public BBParameter<float> from;

	public BBParameter<float> to = 1f;

	public BBParameter<float> time = 1f;

	[BlackboardOnly]
	public BBParameter<float> saveAs;

	protected override void OnUpdate()
	{
		saveAs.value = curve.value.Evaluate(Mathf.Lerp(from.value, to.value, elapsedTime / time.value));
		if (elapsedTime > time.value)
		{
			EndAction();
		}
	}
}
