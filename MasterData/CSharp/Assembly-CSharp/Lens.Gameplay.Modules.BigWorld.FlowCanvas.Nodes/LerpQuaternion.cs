using Lens.Gameplay.Modules.BigWorld.CanvasCore.Animation;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class LerpQuaternion : PureFunctionNode<Quaternion, Quaternion, Quaternion, float, EaseType>
{
	public override Quaternion Invoke(Quaternion a, Quaternion b, float t, EaseType interpolation)
	{
		return Easing.Ease(interpolation, a, b, t);
	}
}
