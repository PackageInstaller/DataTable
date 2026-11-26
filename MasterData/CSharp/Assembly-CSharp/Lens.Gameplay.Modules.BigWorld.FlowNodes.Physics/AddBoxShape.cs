using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.Physics;

[Name("为自身添加Box碰撞盒", 100)]
[Category("Functions/Physics")]
[Description("为自身添加碰撞盒")]
public class AddBoxShape : AddPhysicsShape
{
	private ValueInput<Vector3> center;

	private ValueInput<Vector3> size;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		center = AddValueInput<Vector3>("Center");
		size = AddValueInput<Vector3>("Size");
	}

	protected override Collider CreateShape(ICollider modelCollider, bool isTrigger)
	{
		BoxCollider boxCollider = modelCollider.AddCollider<BoxCollider>(null, isTrigger);
		boxCollider.center = center.value;
		boxCollider.size = size.value;
		return boxCollider;
	}
}
