using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Utility")]
[Description("Return true or false based on the probability settings. The chance is rolled for once whenever the condition is enabled.")]
public class Probability : ConditionTask
{
	public BBParameter<float> probability = 0.5f;

	public BBParameter<float> maxValue = 1f;

	private bool success;

	protected override string info => probability.value / maxValue.value * 100f + "%";

	protected override void OnEnable()
	{
		success = Random.Range(0f, maxValue.value) <= probability.value;
	}

	protected override bool OnCheck()
	{
		return success;
	}
}
