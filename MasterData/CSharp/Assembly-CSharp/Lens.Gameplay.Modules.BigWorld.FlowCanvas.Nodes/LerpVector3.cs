using Lens.Gameplay.Modules.BigWorld.CanvasCore.Animation;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class LerpVector3 : PureFunctionNode<Vector3, Vector3, Vector3, float, EaseType>
{
	public override Vector3 Invoke(Vector3 a, Vector3 b, float t, EaseType interpolation)
	{
		return Easing.Ease(interpolation, a, b, t);
	}
}
