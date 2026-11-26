using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class TweenQuaternion : LatentActionNode<Quaternion, Quaternion, float, AnimationCurve>
{
	public Quaternion value { get; private set; }

	public override IEnumerator Invoke(Quaternion from, Quaternion to, float duration = 1f, AnimationCurve curve = null)
	{
		float t = 0f;
		while (t <= duration)
		{
			t += parentNode.graph.deltaTime;
			value = Quaternion.Lerp(from, to, curve.Evaluate(t / duration));
			yield return null;
		}
	}
}
