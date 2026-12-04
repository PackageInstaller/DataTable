using System.Collections;
using ParadoxNotion.Animation;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class TweenVector3 : LatentActionNode<Vector3, Vector3, float, EaseType>
{
	public Vector3 value { get; private set; }

	public override IEnumerator Invoke(Vector3 from, Vector3 to, float duration = 1f, EaseType interpolation = EaseType.QuadraticInOut)
	{
		float t = 0f;
		while (t <= duration)
		{
			t += parentNode.graph.deltaTime;
			value = Easing.Ease(interpolation, from, to, t / duration);
			yield return null;
		}
	}
}
