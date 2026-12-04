using System.Collections;
using ParadoxNotion.Animation;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class TweenFloat : LatentActionNode<float, float, float, EaseType>
{
	public float value { get; private set; }

	public override IEnumerator Invoke(float from, float to, float duration = 1f, EaseType interpolation = EaseType.QuadraticInOut)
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
