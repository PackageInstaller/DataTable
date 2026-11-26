using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class TweenColor : LatentActionNode<Color, Color, float, AnimationCurve>
{
	public Color value { get; private set; }

	public override IEnumerator Invoke(Color from, Color to, float duration = 1f, AnimationCurve curve = null)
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
