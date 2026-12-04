using ParadoxNotion.Animation;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class LerpQuaternion : PureFunctionNode<Quaternion, Quaternion, Quaternion, float, EaseType>
{
	public override Quaternion Invoke(Quaternion a, Quaternion b, float t, EaseType interpolation)
	{
		return Easing.Ease(interpolation, a, b, t);
	}
}
