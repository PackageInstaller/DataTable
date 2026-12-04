using System.Collections;
using ParadoxNotion.Animation;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Category("Tweening")]
public class TweenPosition : LatentActionNode<Transform, Vector3, float, EaseType, bool>
{
	public override IEnumerator Invoke(Transform transform, Vector3 position, float duration = 0.25f, EaseType interpolation = EaseType.QuadraticInOut, bool relative = false)
	{
		position = (relative ? (transform.localPosition + position) : position);
		if (transform.localPosition != position)
		{
			float t = 0f;
			Vector3 from = transform.localPosition;
			while (t <= duration)
			{
				t += parentNode.graph.deltaTime;
				transform.localPosition = Easing.Ease(interpolation, from, position, t / duration);
				yield return null;
			}
		}
	}
}
