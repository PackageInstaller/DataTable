using System.Collections;
using ParadoxNotion.Animation;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Category("Tweening")]
public class TweenRotation : LatentActionNode<Transform, Vector3, float, EaseType, bool>
{
	public override IEnumerator Invoke(Transform transform, Vector3 rotation, float duration = 0.25f, EaseType interpolation = EaseType.QuadraticInOut, bool relative = false)
	{
		rotation = (relative ? (transform.localEulerAngles + rotation) : rotation);
		if (transform.localEulerAngles != rotation)
		{
			float t = 0f;
			Vector3 from = transform.localEulerAngles;
			while (t <= duration)
			{
				t += parentNode.graph.deltaTime;
				transform.localEulerAngles = Easing.Ease(interpolation, from, rotation, t / duration);
				yield return null;
			}
		}
	}
}
