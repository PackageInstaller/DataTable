using Lens.Gameplay.Modules.BigWorld.CanvasCore.Animation;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class LerpColor : PureFunctionNode<Color, Color, Color, float, EaseType>
{
	public override Color Invoke(Color a, Color b, float t, EaseType interpolation)
	{
		return Easing.Ease(interpolation, a, b, t);
	}
}
