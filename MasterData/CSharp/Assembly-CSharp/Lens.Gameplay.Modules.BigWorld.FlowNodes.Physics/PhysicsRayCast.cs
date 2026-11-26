using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.Physics;

[Name("射线检测", 100)]
[Category("Functions/Physics")]
[Description("从起点方向发射一条射线，检测是否碰撞到物体")]
public class PhysicsRayCast : PhysicsCast
{
	private FlowInput _input;

	private FlowOutput _output;

	private ValueInput<Vector3> origin;

	private ValueInput<Vector3> direction;

	private ValueInput<float> distance;

	private ValueOutput<bool> result;

	private bool _result;

	private ValueOutput<Vector3> hitPoint;

	private Vector3 _hitPoint;

	[Tooltip("射线检测到的Entity")]
	private ValueOutput<EntityHandle> collidedEntity;

	private ValueOutput<Collider> hitCollider;

	private EntityHandle _collidedEntity;

	private Collider _hitCollider;

	[ExposeField]
	private LayerMask layerMask = -1;

	protected override void RegisterPorts()
	{
		_input = AddFlowInput(" ", OnInput);
		_output = AddFlowOutput(" ");
		origin = AddValueInput<Vector3>("起点");
		direction = AddValueInput<Vector3>("方向");
		distance = AddValueInput<float>("长度");
		result = AddValueOutput("是否碰撞", () => _result);
		hitPoint = AddValueOutput("HitPoint", () => _hitPoint);
		collidedEntity = AddValueOutput("Entity", () => _collidedEntity);
		hitCollider = AddValueOutput("Collider", () => _hitCollider);
	}

	private void OnInput(Flow f)
	{
		Ray ray = new Ray(origin.value, direction.value.normalized);
		_result = UnityEngine.Physics.Raycast(ray, out var hitInfo, distance.value, layerMask);
		if (_result)
		{
			_hitPoint = hitInfo.point;
			_collidedEntity = null;
			PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(hitInfo.collider);
			if (entityFromCollider.entityHandle != null)
			{
				_collidedEntity = entityFromCollider.entityHandle;
				if (_collidedEntity.GetEntity<AliveEntity>().data.campType == entity.GetEntity<AliveEntity>().data.campType)
				{
					_result = false;
				}
			}
		}
		else
		{
			_hitPoint = Vector3.zero;
			_collidedEntity = null;
		}
		f.Call(_output);
	}
}
