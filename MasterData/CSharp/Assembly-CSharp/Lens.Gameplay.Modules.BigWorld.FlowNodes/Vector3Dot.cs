using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Operators/Vector3")]
[Name("点乘", 0)]
[Description("返回a和b的数量积")]
public class Vector3Dot : PureFunctionNode<float, Vector3, Vector3>
{
	public override float Invoke(Vector3 a, Vector3 b)
	{
		return Vector3.Dot(a, b);
	}
}
