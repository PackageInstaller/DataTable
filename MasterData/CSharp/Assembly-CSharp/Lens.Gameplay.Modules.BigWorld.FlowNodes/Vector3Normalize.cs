using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Operators/Vector3")]
[Name("归一化", 0)]
[Description("返回a的长度为1的标准向量")]
public class Vector3Normalize : PureFunctionNode<Vector3, Vector3>
{
	[Category("Operators/Vector3")]
	[Name("修改长度", 0)]
	[Description("将a的长度修改为指定值")]
	public class Vector3ChangeLength : PureFunctionNode<Vector3, Vector3, float>
	{
		public override Vector3 Invoke(Vector3 a, float length)
		{
			return a.normalized * length;
		}
	}

	public override Vector3 Invoke(Vector3 a)
	{
		return a.normalized;
	}
}
