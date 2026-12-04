using ParadoxNotion.Animation;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class LerpFloat : PureFunctionNode<float, float, float, float, EaseType>
{
	public override float Invoke(float a, float b, float t, EaseType interpolation)
	{
		return Easing.Ease(interpolation, a, b, t);
	}
}
