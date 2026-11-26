using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.Physics;

[Name("为自身添加Sphere碰撞盒", 100)]
[Category("Functions/Physics")]
[Description("为自身添加碰撞盒")]
public class AddSphereShape : AddPhysicsShape
{
	private ValueInput<Vector3> center;

	private ValueInput<float> radius;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		center = AddValueInput<Vector3>("Center");
		radius = AddValueInput<float>("Radius");
	}

	protected override Collider CreateShape(ICollider modelCollider, bool isTrigger)
	{
		SphereCollider sphereCollider = modelCollider.AddCollider<SphereCollider>(null, isTrigger);
		sphereCollider.center = center.value;
		sphereCollider.radius = radius.value;
		return sphereCollider;
	}
}
