using System.Collections;
using ParadoxNotion.Animation;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Category("Tweening")]
public class TweenScale : LatentActionNode<Transform, Vector3, float, EaseType, bool>
{
	public override IEnumerator Invoke(Transform transform, Vector3 scale, float duration = 0.25f, EaseType interpolation = EaseType.QuadraticInOut, bool relative = false)
	{
		scale = (relative ? (transform.localScale + scale) : scale);
		if (transform.localScale != scale)
		{
			float t = 0f;
			Vector3 from = transform.localScale;
			while (t <= duration)
			{
				t += parentNode.graph.deltaTime;
				transform.localScale = Easing.Ease(interpolation, from, scale, t / duration);
				yield return null;
			}
		}
	}
}
