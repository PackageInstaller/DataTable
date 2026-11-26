using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Operators/Vector3")]
[Name("获取长度", 0)]
[Description("返回Vector3的长度")]
public class Vector3Magnitude : PureFunctionNode<float, Vector3>
{
	public override float Invoke(Vector3 a)
	{
		return a.magnitude;
	}
}
