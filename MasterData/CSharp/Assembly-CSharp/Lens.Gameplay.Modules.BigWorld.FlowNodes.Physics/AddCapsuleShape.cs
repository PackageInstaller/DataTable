using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.Physics;

[Name("为自身添加Capsule碰撞盒", 100)]
[Category("Functions/Physics")]
[Description("为自身添加碰撞盒")]
public class AddCapsuleShape : AddPhysicsShape
{
	private ValueInput<Vector3> center;

	private ValueInput<float> radius;

	private ValueInput<float> height;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		center = AddValueInput<Vector3>("Center");
		radius = AddValueInput<float>("Radius");
		height = AddValueInput<float>("Height");
	}

	protected override Collider CreateShape(ICollider modelCollider, bool isTrigger)
	{
		CapsuleCollider capsuleCollider = modelCollider.AddCollider<CapsuleCollider>(null, isTrigger);
		capsuleCollider.center = center.value;
		capsuleCollider.radius = radius.value;
		capsuleCollider.height = height.value;
		return capsuleCollider;
	}
}
