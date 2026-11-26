using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class TweenFloat : LatentActionNode<float, float, float, AnimationCurve>
{
	public float value { get; private set; }

	public override IEnumerator Invoke(float from, float to, float duration = 1f, AnimationCurve curve = null)
	{
		float t = 0f;
		while (t <= duration)
		{
			t += parentNode.graph.deltaTime;
			value = curve.Evaluate(t / duration) * (to - from) + from;
			yield return null;
		}
	}
}
