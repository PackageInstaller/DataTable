using System.Collections;
using ParadoxNotion.Animation;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class TweenColor : LatentActionNode<Color, Color, float, EaseType>
{
	public Color value { get; private set; }

	public override IEnumerator Invoke(Color from, Color to, float duration = 1f, EaseType interpolation = EaseType.QuadraticInOut)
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
