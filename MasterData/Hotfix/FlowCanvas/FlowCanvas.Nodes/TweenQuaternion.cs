using System.Collections;
using ParadoxNotion.Animation;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class TweenQuaternion : LatentActionNode<Quaternion, Quaternion, float, EaseType>
{
	public Quaternion value { get; private set; }

	public override IEnumerator Invoke(Quaternion from, Quaternion to, float duration = 1f, EaseType interpolation = EaseType.QuadraticInOut)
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
