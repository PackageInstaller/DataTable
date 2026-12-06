using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

[Serializable]
public class GraphCollision
{
	public ColliderType type = ColliderType.Capsule;

	public float diameter = 1f;

	public float height = 2f;

	public float collisionOffset;

	public RayDirection rayDirection = RayDirection.Both;

	public LayerMask mask;

	public LayerMask heightMask = -1;

	public float fromHeight = 100f;

	public bool thickRaycast;

	public float thickRaycastDiameter = 1f;

	public bool unwalkableWhenNoGround = true;

	public bool use2D;

	public bool collisionCheck = true;

	public bool heightCheck = true;

	public Vector3 up;

	private Vector3 upheight;

	private float finalRadius;

	private float finalRaycastRadius;

	public const float RaycastErrorMargin = 0.005f;

	public void Initialize(GraphTransform transform, float scale)
	{
		up = (transform.Transform(Vector3.up) - transform.Transform(Vector3.zero)).normalized;
		upheight = up * height;
		finalRadius = diameter * scale * 0.5f;
		finalRaycastRadius = thickRaycastDiameter * scale * 0.5f;
	}

	public bool Check(Vector3 position)
	{
		if (!collisionCheck)
		{
			return true;
		}
		if (use2D)
		{
			return type switch
			{
				ColliderType.Capsule => throw new Exception("Capsule mode cannot be used with 2D since capsules don't exist in 2D. Please change the Physics Testing -> Collider Type setting."), 
				ColliderType.Sphere => Physics2D.OverlapCircle(position, finalRadius, mask) == null, 
				_ => Physics2D.OverlapPoint(position, mask) == null, 
			};
		}
		position += up * collisionOffset;
		switch (type)
		{
		case ColliderType.Capsule:
			return !Physics.CheckCapsule(position, position + upheight, finalRadius, mask);
		case ColliderType.Sphere:
			return !Physics.CheckSphere(position, finalRadius, mask);
		default:
			switch (rayDirection)
			{
			case RayDirection.Both:
				if (!Physics.Raycast(position, up, height, mask))
				{
					return !Physics.Raycast(position + upheight, -up, height, mask);
				}
				return false;
			case RayDirection.Up:
				return !Physics.Raycast(position, up, height, mask);
			default:
				return !Physics.Raycast(position + upheight, -up, height, mask);
			}
		}
	}

	public Vector3 CheckHeight(Vector3 position)
	{
		RaycastHit hit;
		bool walkable;
		return CheckHeight(position, out hit, out walkable);
	}

	public Vector3 CheckHeight(Vector3 position, out RaycastHit hit, out bool walkable)
	{
		walkable = true;
		if (!heightCheck || use2D)
		{
			hit = default;
			return position;
		}
		if (thickRaycast)
		{
			Ray ray = new Ray(position + up * fromHeight, -up);
			if (Physics.SphereCast(ray, finalRaycastRadius, out hit, fromHeight + 0.005f, heightMask))
			{
				return VectorMath.ClosestPointOnLine(ray.origin, ray.origin + ray.direction, hit.point);
			}
			walkable &= !unwalkableWhenNoGround;
		}
		else
		{
			if (Physics.Raycast(position + up * fromHeight, -up, out hit, fromHeight + 0.005f, heightMask))
			{
				return hit.point;
			}
			walkable &= !unwalkableWhenNoGround;
		}
		return position;
	}

	public Vector3 Raycast(Vector3 origin, out RaycastHit hit, out bool walkable)
	{
		walkable = true;
		if (!heightCheck || use2D)
		{
			hit = default;
			return origin - up * fromHeight;
		}
		if (thickRaycast)
		{
			Ray ray = new Ray(origin, -up);
			if (Physics.SphereCast(ray, finalRaycastRadius, out hit, fromHeight + 0.005f, heightMask))
			{
				return VectorMath.ClosestPointOnLine(ray.origin, ray.origin + ray.direction, hit.point);
			}
			walkable &= !unwalkableWhenNoGround;
		}
		else
		{
			if (Physics.Raycast(origin, -up, out hit, fromHeight + 0.005f, heightMask))
			{
				return hit.point;
			}
			walkable &= !unwalkableWhenNoGround;
		}
		return origin - up * fromHeight;
	}

	public RaycastHit[] CheckHeightAll(Vector3 position)
	{
		if (!heightCheck || use2D)
		{
			RaycastHit raycastHit = new RaycastHit
			{
				point = position,
				distance = 0f
			};
			return new RaycastHit[1] { raycastHit };
		}
		if (thickRaycast)
		{
			return new RaycastHit[0];
		}
		List<RaycastHit> list = new List<RaycastHit>();
		Vector3 vector = position + up * fromHeight;
		Vector3 vector2 = Vector3.zero;
		int num = 0;
		while (true)
		{
			Raycast(vector, out var hit, out var _);
			if (hit.transform == null)
			{
				break;
			}
			if (hit.point != vector2 || list.Count == 0)
			{
				vector = hit.point - up * 0.005f;
				vector2 = hit.point;
				num = 0;
				list.Add(hit);
				continue;
			}
			vector -= up * 0.001f;
			num++;
			if (num <= 10)
			{
				continue;
			}
			Vector3 vector3 = vector;
			string text = vector3.ToString();
			vector3 = vector2;
			Debug.LogError("Infinite Loop when raycasting. Please report this error (arongranberg.com)\n" + text + " : " + vector3.ToString());
			break;
		}
		return list.ToArray();
	}

	public void DeserializeSettingsCompatibility(GraphSerializationContext ctx)
	{
		type = (ColliderType)ctx.reader.ReadInt32();
		diameter = ctx.reader.ReadSingle();
		height = ctx.reader.ReadSingle();
		collisionOffset = ctx.reader.ReadSingle();
		rayDirection = (RayDirection)ctx.reader.ReadInt32();
		mask = ctx.reader.ReadInt32();
		heightMask = ctx.reader.ReadInt32();
		fromHeight = ctx.reader.ReadSingle();
		thickRaycast = ctx.reader.ReadBoolean();
		thickRaycastDiameter = ctx.reader.ReadSingle();
		unwalkableWhenNoGround = ctx.reader.ReadBoolean();
		use2D = ctx.reader.ReadBoolean();
		collisionCheck = ctx.reader.ReadBoolean();
		heightCheck = ctx.reader.ReadBoolean();
	}
}
