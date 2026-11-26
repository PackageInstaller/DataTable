using Lens.Gameplay.Modules.BigWorld.CanvasCore.Animation;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Tweening/Values")]
public class LerpFloat : PureFunctionNode<float, float, float, float, EaseType>
{
	public override float Invoke(float a, float b, float t, EaseType interpolation)
	{
		return Easing.Ease(interpolation, a, b, t);
	}
}
