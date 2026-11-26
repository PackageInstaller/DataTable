using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Operators/Vector3")]
[Name("叉乘", 0)]
[Description("返回a和b的叉乘结果，其结果垂直于a和b")]
public class Vector3Cross : PureFunctionNode<Vector3, Vector3, Vector3>
{
	public override Vector3 Invoke(Vector3 a, Vector3 b)
	{
		return Vector3.Cross(a, b);
	}
}
