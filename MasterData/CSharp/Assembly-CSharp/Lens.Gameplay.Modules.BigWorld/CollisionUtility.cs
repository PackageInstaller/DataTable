using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class CollisionUtility
{
	public enum CollisionType
	{
		Circle,
		Rectangle,
		Sector
	}

	public struct CollisionDebugInfo
	{
		public bool collided;

		public CollisionType collisionType;

		public MyVector3 position;

		public MyVector2 size;

		public MyFloat radius;

		public MyFloat height;

		public MyFloat createdTime;

		public MyVector3 direction;

		public MyFloat angle;

		public MyQuaternion rotation;
	}

	private static List<EntityHandle> m_tempSearchList = new List<EntityHandle>(18);

	private static MyVector2[] tempVectors = new MyVector2[5];

	public static event Action<int, CollisionDebugInfo> onCollisionCheckHandler;

	public static MyVector2 GetColliderSize(List<BaseData.CollisionProperty.Collider> colliderList)
	{
		MyVector2 result = new MyVector2(MyFloat.MinValue, MyFloat.MinValue);
		BaseData.CollisionProperty.Collider collider = colliderList.get_Item(0);
		switch (collider.colliderType)
		{
		case EColliderType.Circle:
		{
			float magnitude = collider.center.ToVector2XZ().magnitude;
			float radius = collider.radius;
			float num = magnitude + radius;
			result.x = MyMath.Max(num * 2f, result.x);
			result.y = MyMath.Max(num * 2f, result.y);
			break;
		}
		case EColliderType.Rectangle:
		{
			MyVector3 myVector = new MyVector3(collider.size.x, collider.height, collider.size.y);
			result.x = MyMath.Max(myVector.x, result.x);
			result.y = MyMath.Max(myVector.z, result.y);
			break;
		}
		}
		return result;
	}

	public static MyFloat GetColliderRadius(List<BaseData.CollisionProperty.Collider> colliderList)
	{
		MyFloat myFloat = MyFloat.MinValue;
		foreach (BaseData.CollisionProperty.Collider collider in colliderList)
		{
			switch (collider.colliderType)
			{
			case EColliderType.Capsule:
			{
				float magnitude2 = collider.center.ToVector2XZ().magnitude;
				float radius2 = collider.radius;
				myFloat = MyMath.Max(magnitude2 + radius2, myFloat);
				break;
			}
			case EColliderType.Rectangle:
				myFloat = MyMath.Max(collider.center.ToVector2XZ().magnitude + collider.radius, myFloat);
				break;
			case EColliderType.Circle:
			{
				float magnitude = collider.center.ToVector2XZ().magnitude;
				float radius = collider.radius;
				myFloat = MyMath.Max(magnitude + radius, myFloat);
				break;
			}
			}
		}
		return myFloat;
	}

	public static MyFloat GetColliderHeight(List<BaseData.CollisionProperty.Collider> colliderList)
	{
		MyFloat myFloat = MyFloat.MinValue;
		foreach (BaseData.CollisionProperty.Collider collider in colliderList)
		{
			switch (collider.colliderType)
			{
			case EColliderType.Circle:
			{
				Vector3 center2 = collider.center;
				float height2 = collider.height;
				myFloat = MyMath.Max(center2.y + height2, myFloat);
				break;
			}
			case EColliderType.Rectangle:
			{
				Vector3 center = collider.center;
				float height = collider.height;
				myFloat = MyMath.Max(center.y + height, myFloat);
				break;
			}
			}
		}
		return myFloat;
	}

	[Obsolete("使用CollisionManager")]
	public static void CheckRectangleCollision(int entityID, ECampTypeFilter campType, Vector3 size, Vector3 rectPosition, Quaternion rectRot, ref List<EntityHandle> result, int collisionLayer, bool drawPreview = true, long entityTypeMask = 4294967295L)
	{
		foreach (CollisionInfo item in CollisionManager.BoxOverlap(new BoxRaycast
		{
			center = rectPosition + new Vector3(0f, size.y / 2f, 0f),
			halfExtents = size / 2f,
			rot = rectRot
		}, new CollisionFilter
		{
			typeFilter = entityTypeMask,
			campMask = campType
		}))
		{
			result.Add(item.entity);
		}
	}

	[Obsolete("使用CollisionManager")]
	public static void CheckCircleCollision(int entityID, ECampTypeFilter campType, Vector3 pos, MyFloat radius, MyFloat height, ref List<EntityHandle> result, int collisionLayer, bool drawPreview = true, long entityTypeMask = 2305843043256233294L, bool onlyCheckCharacter = false)
	{
		foreach (CollisionInfo item in CollisionManager.SphereOverlap(new SphereRaycast
		{
			center = pos + new Vector3(0f, height / 2, 0f),
			radius = radius
		}, new CollisionFilter
		{
			typeFilter = entityTypeMask,
			campMask = campType
		}, ignoreRepeat: false, drawDebug: true, onlyCheckCharacter))
		{
			result.Add(item.entity);
		}
	}

	[Obsolete("使用CollisionManager")]
	public static void CheckSectorCollision(int entityID, ECampTypeFilter campType, Vector3 sectorPosition, Vector2 direction, MyFloat angle, MyFloat radius, MyFloat height, ref List<EntityHandle> result, int collisionLayer, bool drawPreview = true, long entityTypeMask = 2305843043256233294L, bool onlyCheckCharacter = false)
	{
		foreach (CollisionInfo item in CollisionManager.SectorOverlap(new SectorRaycast
		{
			center = sectorPosition + new Vector3(0f, height / 2, 0f),
			radius = radius,
			dir = direction.ToVector3XZ(),
			angle = angle
		}, new CollisionFilter
		{
			typeFilter = entityTypeMask,
			campMask = campType
		}, onlyCheckCharacter))
		{
			result.Add(item.entity);
		}
	}

	public static List<CollisionInfo> CheckRingCollision(CollisionFilter collisionFilter, RingRaycast ringRaycast, List<Collider> colliders)
	{
		CapsuleRaycast raycast = new CapsuleRaycast
		{
			point1 = ringRaycast.topPos,
			point2 = ringRaycast.botPos,
			radius = ringRaycast.radius
		};
		List<CollisionInfo> list = CollisionManager.CapsuleOverlap(raycast, collisionFilter, colliders, ignoreRepeat: false, drawDebug: false);
		if (Macro.displayCollisionCheckBox)
		{
			VisualizeDebugManager.DrawCylinder(ringRaycast.botPos, ringRaycast.topPos, ringRaycast.radius, 24, Color.red);
			VisualizeDebugManager.DrawCylinder(ringRaycast.botPos, ringRaycast.topPos, ringRaycast.innerRadius, 24, Color.red);
		}
		Vector3 point = raycast.point1 + ringRaycast.rot * new Vector3(0f, -20f, 0f);
		Vector3 point2 = raycast.point2 + ringRaycast.rot * new Vector3(0f, 20f, 0f);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			CollisionInfo collisionInfo = list.get_Item(num);
			if (ringRaycast.radius > ringRaycast.innerRadius)
			{
				if (IsInnerCylinder(collisionInfo.collider, point, point2, ringRaycast.innerRadius) || !CastCylinder(collisionInfo.collider, raycast.point1, raycast.point2, ringRaycast.radius))
				{
					list.RemoveAt(num);
				}
			}
			else if (!CastCylinder(collisionInfo.collider, raycast.point1, raycast.point2, ringRaycast.radius))
			{
				list.RemoveAt(num);
			}
		}
		if (colliders != null)
		{
			for (int num2 = colliders.Count - 1; num2 >= 0; num2--)
			{
				Collider collider = colliders.get_Item(num2);
				if (ringRaycast.radius > ringRaycast.innerRadius && (IsInnerCylinder(collider, point, point2, ringRaycast.innerRadius) || !CastCylinder(collider, raycast.point1, raycast.point2, ringRaycast.radius)))
				{
					colliders.RemoveAt(num2);
				}
			}
		}
		return list;
	}

	public static List<CollisionInfo> CheckRingCollision(CollisionFilter collisionFilter, RingRaycast ringRaycast, float angle, List<Collider> colliders)
	{
		if (angle <= 0f)
		{
			angle = 360f;
		}
		CapsuleRaycast raycast = new CapsuleRaycast
		{
			point1 = ringRaycast.topPos,
			point2 = ringRaycast.botPos,
			radius = ringRaycast.radius
		};
		Quaternion rot = ringRaycast.rot;
		float radius = ringRaycast.radius;
		float innerRadius = ringRaycast.innerRadius;
		List<CollisionInfo> list = CollisionManager.CapsuleOverlap(raycast, collisionFilter, colliders, ignoreRepeat: false, drawDebug: false);
		if (Macro.displayCollisionCheckBox)
		{
			Vector3 axis = rot * Vector3.up;
			Vector3 vector = rot * Vector3.forward;
			Vector3 normalized = (Quaternion.AngleAxis((0f - angle) / 2f, axis) * vector).normalized;
			Vector3 normalized2 = (Quaternion.AngleAxis(angle / 2f, axis) * vector).normalized;
			VisualizeDebugManager.DrawWireArc(raycast.point1, rot, angle, radius, 24, Color.red, 3f);
			VisualizeDebugManager.DrawWireArc(raycast.point1, rot, angle, innerRadius, 24, Color.red, 3f);
			VisualizeDebugManager.DrawLine(raycast.point1 + normalized * radius, raycast.point1 + normalized * innerRadius, Color.red, 3f);
			VisualizeDebugManager.DrawLine(raycast.point1 + normalized2 * radius, raycast.point1 + normalized2 * innerRadius, Color.red, 3f);
			VisualizeDebugManager.DrawWireArc(raycast.point2, rot, angle, radius, 24, Color.red, 3f);
			VisualizeDebugManager.DrawWireArc(raycast.point2, rot, angle, innerRadius, 24, Color.red, 3f);
			VisualizeDebugManager.DrawLine(raycast.point2 + normalized * radius, raycast.point2 + normalized * innerRadius, Color.red, 3f);
			VisualizeDebugManager.DrawLine(raycast.point2 + normalized2 * radius, raycast.point2 + normalized2 * innerRadius, Color.red, 3f);
			VisualizeDebugManager.DrawLine(raycast.point1 + normalized * radius, raycast.point2 + normalized * radius, Color.red, 3f);
			VisualizeDebugManager.DrawLine(raycast.point1 + normalized * innerRadius, raycast.point2 + normalized * innerRadius, Color.red, 3f);
			VisualizeDebugManager.DrawLine(raycast.point1 + normalized2 * radius, raycast.point2 + normalized2 * radius, Color.red, 3f);
			VisualizeDebugManager.DrawLine(raycast.point1 + normalized2 * innerRadius, raycast.point2 + normalized2 * innerRadius, Color.red, 3f);
		}
		Vector3 vector2 = (ringRaycast.topPos + ringRaycast.botPos) / 2f;
		Vector3 to = ringRaycast.rot * Vector3.forward;
		to.y = 0f;
		Vector3 point = raycast.point1 + ringRaycast.rot * new Vector3(0f, -20f, 0f);
		Vector3 point2 = raycast.point2 + ringRaycast.rot * new Vector3(0f, 20f, 0f);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			CollisionInfo collisionInfo = list.get_Item(num);
			Vector3 vector3 = collisionInfo.collider.bounds.center - vector2;
			vector3.y = 0f;
			float num2 = Vector3.Angle(vector3, to);
			if (ringRaycast.radius > ringRaycast.innerRadius)
			{
				if (IsInnerCylinder(collisionInfo.collider, point, point2, ringRaycast.innerRadius) || !CastCylinder(collisionInfo.collider, raycast.point1, raycast.point2, ringRaycast.radius) || num2 > angle / 2f)
				{
					list.RemoveAt(num);
				}
			}
			else if (num2 > angle / 2f || !CastCylinder(collisionInfo.collider, raycast.point1, raycast.point2, ringRaycast.radius))
			{
				list.RemoveAt(num);
			}
		}
		if (colliders != null)
		{
			for (int num3 = colliders.Count - 1; num3 >= 0; num3--)
			{
				Collider collider = colliders.get_Item(num3);
				Vector3 vector4 = collider.bounds.center - vector2;
				vector4.y = 0f;
				float num4 = Vector3.Angle(vector4, to);
				if (IsInnerCylinder(collider, point, point2, ringRaycast.innerRadius) || !CastCylinder(collider, raycast.point1, raycast.point2, ringRaycast.radius) || num4 > angle / 2f)
				{
					colliders.RemoveAt(num3);
				}
			}
		}
		return list;
	}

	private static bool InnerCheck_RectToCircle(MyVector2 relMin, MyVector2 relMax, MyVector2 relCirclePos, MyFloat circleRadius)
	{
		if (PointDistanceToRectSquared(relCirclePos, relMin, relMax) < circleRadius * circleRadius)
		{
			return true;
		}
		return false;
	}

	private static bool InnerCheck_SectorToCircle(MyVector2 sectorCenter, MyVector2 sectorStart, MyVector2 sectorEnd, MyFloat sectorRadiusSquared, MyVector2 circlePos, MyFloat circleRadius)
	{
		MyVector2 normalized = (sectorCenter - circlePos).normalized;
		if (!isInsideSector(circlePos + normalized * circleRadius, sectorCenter, sectorStart, sectorEnd, sectorRadiusSquared) && !LineSphere(sectorCenter, sectorStart, circlePos, circleRadius) && !LineSphere(sectorCenter, sectorEnd, circlePos, circleRadius))
		{
			return false;
		}
		return true;
	}

	private static bool InnerCheck_SectorToRect(MyVector2 sectorCenter, MyVector2 sectorStartDir, MyVector2 sectorEndDir, MyFloat sectorRadius, MyVector2 rectCenter, MyVector2 axis0, MyVector2 axis1, MyVector2 extents)
	{
		tempVectors[0] = (tempVectors[4] = rectCenter - axis1 * extents.x + axis0 * extents.y);
		tempVectors[1] = rectCenter + axis1 * extents.x + axis0 * extents.y;
		tempVectors[2] = rectCenter + axis1 * extents.x - axis0 * extents.y;
		tempVectors[3] = rectCenter - axis1 * extents.x - axis0 * extents.y;
		MyVector2 p2end = sectorCenter + sectorStartDir;
		MyVector2 p2end2 = sectorCenter + sectorEndDir;
		for (int i = 0; i < 4; i++)
		{
			MyVector2 myVector = tempVectors[i];
			MyVector2 myVector2 = tempVectors[i + 1];
			if (isInsideSector(myVector, sectorCenter, sectorStartDir, sectorEndDir, sectorRadius * sectorRadius) || isInsideSector(myVector2, sectorCenter, sectorStartDir, sectorEndDir, sectorRadius * sectorRadius))
			{
				return true;
			}
			if (IntersectLineSegments(myVector, myVector2, sectorCenter, p2end, out var intersection) || IntersectLineSegments(myVector, myVector2, sectorCenter, p2end2, out intersection))
			{
				return true;
			}
			if (IntersectSegmentCircle(sectorCenter.x, sectorCenter.y, sectorRadius, myVector, myVector2, out intersection, out var _) <= 0)
			{
				continue;
			}
			MyVector2 v = intersection - sectorCenter;
			if (isClockwise(sectorStartDir, sectorEndDir))
			{
				if (isClockwise(sectorStartDir, v) && !isClockwise(sectorEndDir, v))
				{
					return true;
				}
			}
			else if (isClockwise(sectorStartDir, v) || !isClockwise(sectorEndDir, v))
			{
				return true;
			}
		}
		return false;
	}

	private static bool InnerCheck_RectToRect(MyVector2 a_axis0, MyVector2 a_axis1, MyVector2 a_extents, MyVector2 a_center, MyVector2 b_axis0, MyVector2 b_axis1, MyVector2 b_extents, MyVector2 b_center)
	{
		MyFloat x = a_extents.x;
		MyFloat y = a_extents.y;
		MyFloat x2 = b_extents.x;
		MyFloat y2 = b_extents.y;
		MyVector2 v = b_center - a_center;
		MyFloat myFloat = MyMath.Abs(MyMath.Dot(a_axis0, b_axis0));
		MyFloat myFloat2 = MyMath.Abs(MyMath.Dot(a_axis0, b_axis1));
		if (MyMath.Abs(MyMath.Dot(a_axis0, v)) > x + x2 * myFloat + y2 * myFloat2)
		{
			return false;
		}
		MyFloat myFloat3 = MyMath.Abs(MyMath.Dot(a_axis1, b_axis0));
		MyFloat myFloat4 = MyMath.Abs(MyMath.Dot(a_axis1, b_axis1));
		if (MyMath.Abs(MyMath.Dot(a_axis1, v)) <= y + x2 * myFloat3 + y2 * myFloat4 && MyMath.Abs(MyMath.Dot(b_axis0, v)) <= x2 + x * myFloat + y * myFloat3)
		{
			return MyMath.Abs(MyMath.Dot(b_axis1, v)) <= y2 + x * myFloat2 + y * myFloat4;
		}
		return false;
	}

	private static bool InnerCheck_CircleToCircle(MyVector2 a_center, MyFloat a_radius, MyVector2 b_center, MyFloat b_radius)
	{
		MyFloat myFloat = a_radius + b_radius;
		return MyVector2.DistanceSquared(a_center, b_center) < myFloat * myFloat;
	}

	public static bool IsInnerCylinder(Collider collider, Vector3 point1, Vector3 point2, float radius)
	{
		Vector3[] boundingBoxCorners = GetBoundingBoxCorners(collider.bounds);
		for (int i = 0; i < boundingBoxCorners.Length; i++)
		{
			if (!IsPointInsideCylinder(boundingBoxCorners[i], point1, point2, radius))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CastCylinder(Collider collider, Vector3 point1, Vector3 point2, float radius)
	{
		Vector3[] boundingBoxCorners = GetBoundingBoxCorners(collider.bounds);
		for (int i = 0; i < boundingBoxCorners.Length; i++)
		{
			if (IsPointInsideCylinder(boundingBoxCorners[i], point1, point2, radius))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsBetweenPoints(Vector3 point, Vector3 point1, Vector3 point2)
	{
		float num = Vector3.Dot(point - point1, point2 - point1);
		if (num >= 0f)
		{
			return num <= (point2 - point1).sqrMagnitude;
		}
		return false;
	}

	private static Vector3 ProjectPointOnLine(Vector3 linePoint1, Vector3 linePoint2, Vector3 point)
	{
		Vector3 normalized = (linePoint2 - linePoint1).normalized;
		float num = Vector3.Dot(point - linePoint1, normalized);
		return linePoint1 + num * normalized;
	}

	public static bool IsPointInsideCylinder(Vector3 point, Vector3 cylinderPoint1, Vector3 cylinderPoint2, float cylinderRadius)
	{
		if (Vector3.Distance(ProjectPointOnLine(cylinderPoint1, cylinderPoint2, point), point) < cylinderRadius)
		{
			return IsBetweenPoints(point, cylinderPoint1, cylinderPoint2);
		}
		return false;
	}

	private static Vector3[] GetBoundingBoxCorners(Bounds bounds)
	{
		return new Vector3[8]
		{
			bounds.min,
			new Vector3(bounds.min.x, bounds.min.y, bounds.max.z),
			new Vector3(bounds.min.x, bounds.max.y, bounds.min.z),
			new Vector3(bounds.min.x, bounds.max.y, bounds.max.z),
			new Vector3(bounds.max.x, bounds.min.y, bounds.min.z),
			new Vector3(bounds.max.x, bounds.min.y, bounds.max.z),
			new Vector3(bounds.max.x, bounds.max.y, bounds.min.z),
			bounds.max
		};
	}

	private static MyFloat PointDistanceToRectSquared(MyVector2 point, MyVector2 rectMin, MyVector2 rectMax)
	{
		MyFloat myFloat = MyMath.Max(MyMath.Max(rectMin.x - point.x, point.x - rectMax.x), MyFloat.Zero);
		MyFloat myFloat2 = MyMath.Max(MyMath.Max(rectMin.y - point.y, point.y - rectMax.y), MyFloat.Zero);
		return myFloat * myFloat + myFloat2 * myFloat2;
	}

	private static bool isInsideSector(MyVector2 point, MyVector2 sectorCenter, MyVector2 sectorStart, MyVector2 sectorEnd, MyFloat radiusSquared)
	{
		MyVector2 myVector = new MyVector2(point.x - sectorCenter.x, point.y - sectorCenter.y);
		if (isClockwise(sectorStart, myVector) && !isClockwise(sectorEnd, myVector))
		{
			return isWithinRadius(myVector, radiusSquared);
		}
		return false;
	}

	private static bool LineSphere(MyVector2 lineStart, MyVector2 lineDirection, MyVector2 circleCenter, MyFloat circleRadius)
	{
		MyVector2 end = lineStart + lineDirection;
		return MyVector2.DistanceSquared(FindNearestPointOnLine(circleCenter, lineStart, end), circleCenter) < circleRadius * circleRadius;
	}

	private static MyVector2 FindNearestPointOnLine(MyVector2 point, MyVector2 origin, MyVector2 end)
	{
		MyVector2 myVector = end - origin;
		MyFloat magnitude = myVector.magnitude;
		myVector.Normalize();
		MyFloat value = MyVector2.Dot(point - origin, myVector);
		value = MyMath.Clamp(value, MyFloat.Zero, magnitude);
		return origin + myVector * value;
	}

	public static bool isClockwise(MyVector2 v1, MyVector2 v2)
	{
		return -v1.x * v2.y + v1.y * v2.x > 0;
	}

	private static bool isWithinRadius(MyVector2 v, MyFloat radiusSquared)
	{
		return v.x * v.x + v.y * v.y <= radiusSquared;
	}

	private static bool isPointInRectangle(MyVector2 relPoint, MyVector2 extents)
	{
		if (relPoint.x > -extents.x && relPoint.x < extents.x)
		{
			if (relPoint.y > -extents.y)
			{
				return relPoint.y < extents.y;
			}
			return false;
		}
		return false;
	}

	private static void Swap<T>(ref T lhs, ref T rhs)
	{
		T val = lhs;
		lhs = rhs;
		rhs = val;
	}

	private static bool Approximately(MyFloat a, MyFloat b)
	{
		return MyMath.Abs(a - b) <= MyFloat.One / 10;
	}

	private static MyFloat CrossProduct2D(MyVector2 a, MyVector2 b)
	{
		return a.x * b.y - b.x * a.y;
	}

	public static bool IntersectLineSegments(MyVector2 p1start, MyVector2 p1end, MyVector2 p2start, MyVector2 p2end, out MyVector2 intersection)
	{
		MyVector2 myVector = p1end - p1start;
		MyVector2 myVector2 = p2end - p2start;
		MyVector2 myVector3 = p2start - p1start;
		MyFloat myFloat = CrossProduct2D(myVector, myVector2);
		if (Approximately(myFloat, MyFloat.Zero))
		{
			if (Approximately(CrossProduct2D(myVector3, myVector), MyFloat.Zero))
			{
				MyFloat myFloat2 = MyVector2.Dot(myVector, myVector);
				MyFloat myFloat3 = MyVector2.Dot(myVector2, myVector);
				MyFloat lhs = MyVector2.Dot(myVector3, myVector / myFloat2);
				MyFloat rhs = lhs + myFloat3 / myFloat2;
				if (myFloat3 < 0)
				{
					Swap(ref lhs, ref rhs);
				}
				if (lhs <= 1 && rhs >= 0)
				{
					MyFloat myFloat4 = MyMath.Lerp(MyMath.Max(MyFloat.Zero, lhs), MyMath.Min(MyFloat.One, rhs), MyFloat.Half);
					intersection = p1start + myFloat4 * myVector;
					return true;
				}
				intersection = MyVector2.zero;
				return false;
			}
			intersection = MyVector2.zero;
			return false;
		}
		MyFloat myFloat5 = CrossProduct2D(myVector3, myVector2) / myFloat;
		MyFloat myFloat6 = CrossProduct2D(myVector3, myVector) / myFloat;
		if (myFloat5 >= 0 && myFloat5 <= 1 && myFloat6 >= 0 && myFloat6 <= 1)
		{
			intersection = p1start + myFloat5 * myVector;
			return true;
		}
		intersection = MyVector2.zero;
		return false;
	}

	private static int IntersectSegmentCircle(MyFloat cx, MyFloat cy, MyFloat radius, MyVector2 segmentStart, MyVector2 segmentEnd, out MyVector2 intersection1, out MyVector2 intersection2)
	{
		MyFloat myFloat = segmentEnd.x - segmentStart.x;
		MyFloat myFloat2 = segmentEnd.y - segmentStart.y;
		MyFloat myFloat3 = myFloat * myFloat + myFloat2 * myFloat2;
		MyFloat myFloat4 = 2 * (myFloat * (segmentStart.x - cx) + myFloat2 * (segmentStart.y - cy));
		MyFloat myFloat5 = (segmentStart.x - cx) * (segmentStart.x - cx) + (segmentStart.y - cy) * (segmentStart.y - cy) - radius * radius;
		MyFloat myFloat6 = myFloat4 * myFloat4 - 4 * myFloat3 * myFloat5;
		int num = 0;
		if ((double)(float)myFloat3 <= 1E-07 || myFloat6 < 0)
		{
			intersection1 = new MyVector2(MyFloat.MaxValue, MyFloat.MaxValue);
			intersection2 = new MyVector2(MyFloat.MaxValue, MyFloat.MaxValue);
			num = 0;
		}
		else if (myFloat6 == 0)
		{
			MyFloat myFloat7 = -myFloat4 / (2 * myFloat3);
			intersection1 = new MyVector2(segmentStart.x + myFloat7 * myFloat, segmentStart.y + myFloat7 * myFloat2);
			intersection2 = new MyVector2(MyFloat.MaxValue, MyFloat.MaxValue);
			num = 1;
		}
		else
		{
			MyFloat myFloat7 = (-myFloat4 + MyMath.Sqrt(myFloat6)) / (2 * myFloat3);
			intersection1 = new MyVector2(segmentStart.x + myFloat7 * myFloat, segmentStart.y + myFloat7 * myFloat2);
			myFloat7 = (-myFloat4 - MyMath.Sqrt(myFloat6)) / (2 * myFloat3);
			intersection2 = new MyVector2(segmentStart.x + myFloat7 * myFloat, segmentStart.y + myFloat7 * myFloat2);
			num = 2;
		}
		switch (num)
		{
		case 2:
			if (!PointInSegmentRange(intersection2, segmentStart, segmentEnd))
			{
				intersection2 = new MyVector2(MyFloat.MaxValue, MyFloat.MaxValue);
				num--;
			}
			if (!PointInSegmentRange(intersection1, segmentStart, segmentEnd))
			{
				intersection1 = intersection2;
				intersection2 = new MyVector2(MyFloat.MaxValue, MyFloat.MaxValue);
				num--;
			}
			break;
		case 1:
			if (!PointInSegmentRange(intersection1, segmentStart, segmentEnd))
			{
				intersection1 = new MyVector2(MyFloat.MaxValue, MyFloat.MaxValue);
				num--;
			}
			break;
		}
		return num;
	}

	private static bool PointInSegmentRange(MyVector2 p, MyVector2 s, MyVector2 e)
	{
		MyFloat myFloat = MyMath.Max(s.x, e.x);
		MyFloat myFloat2 = MyMath.Min(s.x, e.x);
		MyFloat myFloat3 = MyMath.Max(s.y, e.y);
		MyFloat myFloat4 = MyMath.Min(s.y, e.y);
		if (p.x >= myFloat2 && p.x <= myFloat && p.y >= myFloat4)
		{
			return p.y <= myFloat3;
		}
		return false;
	}

	public static bool CheckBoxToBoxIntersectionDetection(BoxRaycast boxRaycast, BoxRaycast boxRaycast1)
	{
		Matrix4x4 matrix4x = Matrix4x4.Rotate(boxRaycast.rot);
		Matrix4x4 matrix4x2 = Matrix4x4.Rotate(boxRaycast1.rot);
		Vector3 vector = matrix4x.GetColumn(0);
		Vector3 vector2 = matrix4x.GetColumn(1);
		Vector3 vector3 = matrix4x.GetColumn(2);
		Vector3 vector4 = matrix4x2.GetColumn(0);
		Vector3 vector5 = matrix4x2.GetColumn(1);
		Vector3 vector6 = matrix4x2.GetColumn(2);
		Vector3 tocenter = boxRaycast1.center - boxRaycast.center;
		if (!CheckAxis(vector, vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(vector2, vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(vector3, vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(vector4, vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(vector5, vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(vector6, vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(Vector3.Cross(vector, vector4), vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(Vector3.Cross(vector, vector5), vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(Vector3.Cross(vector, vector6), vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(Vector3.Cross(vector2, vector4), vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(Vector3.Cross(vector2, vector5), vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(Vector3.Cross(vector2, vector6), vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(Vector3.Cross(vector3, vector4), vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(Vector3.Cross(vector3, vector5), vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		if (!CheckAxis(Vector3.Cross(vector3, vector6), vector, vector2, vector3, vector4, vector5, vector6, boxRaycast.halfExtents, boxRaycast1.halfExtents, tocenter))
		{
			return false;
		}
		return true;
	}

	public static bool CheckBoxToSphereIntersectionDetection(BoxRaycast boxRaycast, SphereRaycast sphereRaycast)
	{
		Matrix4x4 matrix4x = Matrix4x4.Rotate(boxRaycast.rot);
		Vector3 vector = matrix4x.GetColumn(0);
		Vector3 vector2 = matrix4x.GetColumn(1);
		Vector3 vector3 = matrix4x.GetColumn(2);
		Vector3 lhs = sphereRaycast.center - boxRaycast.center;
		float value = Vector3.Dot(lhs, vector);
		float value2 = Vector3.Dot(lhs, vector2);
		float value3 = Vector3.Dot(lhs, vector3);
		Vector3 zero = Vector3.zero;
		zero.x = Mathf.Clamp(value, 0f - boxRaycast.halfExtents.x, boxRaycast.halfExtents.x);
		zero.y = Mathf.Clamp(value2, 0f - boxRaycast.halfExtents.y, boxRaycast.halfExtents.y);
		zero.z = Mathf.Clamp(value3, 0f - boxRaycast.halfExtents.z, boxRaycast.halfExtents.z);
		return (boxRaycast.center + vector * zero.x + vector2 * zero.y + vector3 * zero.z - sphereRaycast.center).sqrMagnitude <= sphereRaycast.radius * sphereRaycast.radius;
	}

	public static bool CheckBoxToSectorIntersectionDetection(BoxRaycast boxRaycast, SectorRaycastInfo sectorRaycastInfo)
	{
		if (!IntersectBoxCylinder(boxRaycast, sectorRaycastInfo.botPos, sectorRaycastInfo.topPos, sectorRaycastInfo.radius))
		{
			return false;
		}
		if (IsBoxInSectorAngle(new Vector3(0f - boxRaycast.center.x, 0f - boxRaycast.center.y, boxRaycast.center.z), sectorRaycastInfo))
		{
			return true;
		}
		if (IsBoxInSectorAngle(new Vector3(0f - boxRaycast.halfExtents.x, 0f - boxRaycast.halfExtents.y, 0f - boxRaycast.halfExtents.z), sectorRaycastInfo))
		{
			return true;
		}
		if (IsBoxInSectorAngle(new Vector3(boxRaycast.halfExtents.x, 0f - boxRaycast.halfExtents.y, 0f - boxRaycast.halfExtents.z), sectorRaycastInfo))
		{
			return true;
		}
		if (IsBoxInSectorAngle(new Vector3(0f - boxRaycast.halfExtents.x, boxRaycast.halfExtents.y, 0f - boxRaycast.halfExtents.z), sectorRaycastInfo))
		{
			return true;
		}
		if (IsBoxInSectorAngle(new Vector3(boxRaycast.halfExtents.x, boxRaycast.halfExtents.y, 0f - boxRaycast.halfExtents.z), sectorRaycastInfo))
		{
			return true;
		}
		if (IsBoxInSectorAngle(new Vector3(0f - boxRaycast.halfExtents.x, 0f - boxRaycast.halfExtents.y, boxRaycast.halfExtents.z), sectorRaycastInfo))
		{
			return true;
		}
		if (IsBoxInSectorAngle(new Vector3(0f - boxRaycast.halfExtents.x, 0f - boxRaycast.halfExtents.y, boxRaycast.halfExtents.z), sectorRaycastInfo))
		{
			return true;
		}
		if (IsBoxInSectorAngle(new Vector3(0f - boxRaycast.halfExtents.x, 0f - boxRaycast.halfExtents.y, boxRaycast.halfExtents.z), sectorRaycastInfo))
		{
			return true;
		}
		if (IsBoxInSectorAngle(new Vector3(0f - boxRaycast.halfExtents.x, 0f - boxRaycast.halfExtents.y, boxRaycast.halfExtents.z), sectorRaycastInfo))
		{
			return true;
		}
		return false;
	}

	public static bool CheckBoxToCapsuleIntersectionDetection(BoxRaycast box, CapsuleRaycast capsule)
	{
		Matrix4x4 inverse = Matrix4x4.TRS(box.center, box.rot, Vector3.one).inverse;
		Vector3 a = inverse.MultiplyPoint(capsule.point1);
		Vector3 b = inverse.MultiplyPoint(capsule.point2);
		Vector3 vector = ClosestPointOnLineSegment(a, b, Vector3.zero);
		Vector3 b2 = ClosestPointOnAABB(-box.halfExtents, box.halfExtents, vector);
		return Vector3.Distance(vector, b2) <= capsule.radius;
	}

	public static bool CheckSphereToSphereIntersectionDetection(SphereRaycast sphereRaycast0, SphereRaycast sphereRaycast1)
	{
		return Vector3.Distance(sphereRaycast0.center, sphereRaycast1.center) < sphereRaycast0.radius + sphereRaycast1.radius;
	}

	public static bool IntersectBoxCylinder(BoxRaycast box, Vector3 cylinderBottom, Vector3 cylinderTop, float cylinderRadius)
	{
		Matrix4x4 matrix4x = Matrix4x4.Rotate(box.rot);
		Vector3 lhs = matrix4x.GetColumn(0);
		Vector3 lhs2 = matrix4x.GetColumn(1);
		Vector3 lhs3 = matrix4x.GetColumn(2);
		Vector3 normalized = (cylinderTop - cylinderBottom).normalized;
		float max = Vector3.Distance(cylinderTop, cylinderBottom);
		float value = Vector3.Dot(box.center - cylinderBottom, normalized);
		Vector3 vector = cylinderBottom + normalized * Mathf.Clamp(value, 0f, max);
		Vector3 vector2 = box.center - vector;
		float num = Mathf.Abs(Vector3.Dot(lhs, vector2.normalized)) * box.halfExtents.x + Mathf.Abs(Vector3.Dot(lhs2, vector2.normalized)) * box.halfExtents.y + Mathf.Abs(Vector3.Dot(lhs3, vector2.normalized)) * box.halfExtents.z;
		return vector2.magnitude <= cylinderRadius + num;
	}

	public static bool CheckSphereToSectorIntersectionDetection(SphereRaycast sphere, SectorRaycastInfo sector)
	{
		if (!IntersectSphereCylinder(sphere, sector.botPos, sector.topPos, sector.radius))
		{
			return false;
		}
		if (IsSphereCompletelyInSectorAngle(sphere, sector))
		{
			return true;
		}
		return DoesSphereIntersectSectorBoundary(sphere, sector);
	}

	public static bool CheckSphereToCapsuleIntersectionDetection(SphereRaycast sphere, CapsuleRaycast capsule)
	{
		Vector3 b = ClosestPointOnLineSegment(capsule.point1, capsule.point2, sphere.center);
		return Vector3.Distance(sphere.center, b) <= capsule.radius + sphere.radius;
	}

	public static bool CheckCapsuleToSectorIntersectionDetection(SectorRaycastInfo sector, CapsuleRaycast capsule)
	{
		if (!IntersectCapsuleCylinder(capsule, sector.botPos, sector.topPos, sector.radius))
		{
			return false;
		}
		return IsCapsuleInSectorAngle(capsule, sector);
	}

	public static bool CheckCapsuleToCapsuleIntersectionDetection(CapsuleRaycast capsule0, CapsuleRaycast capsule1)
	{
		return ShortestDistanceBetweenSegments(capsule0.point1, capsule0.point2, capsule1.point1, capsule1.point2) <= capsule0.radius + capsule1.radius;
	}

	public static bool CheckSectorToSectorIntersectionDetection(SectorRaycastInfo sectorA, SectorRaycastInfo sectorB)
	{
		if (!IntersectCylinders(sectorA, sectorB))
		{
			return false;
		}
		return DoSectorAnglesOverlap(sectorA, sectorB);
	}

	private static bool DoSectorAnglesOverlap(SectorRaycastInfo sectorA, SectorRaycastInfo sectorB)
	{
		Matrix4x4 matrix4x = Matrix4x4.Rotate(sectorA.rot);
		Matrix4x4 matrix4x2 = Matrix4x4.Rotate(sectorB.rot);
		Vector3 vector = matrix4x * Vector3.forward;
		Vector3 vector2 = matrix4x2 * Vector3.forward;
		float num = sectorA.angle * 0.5f;
		float num2 = sectorB.angle * 0.5f;
		Vector3 leftDirA = Quaternion.AngleAxis((0f - num) * 57.29578f, sectorA.dir) * vector;
		Vector3 rightDirA = Quaternion.AngleAxis(num * 57.29578f, sectorA.dir) * vector;
		Vector3 vector3 = Quaternion.AngleAxis((0f - num2) * 57.29578f, sectorB.dir) * vector2;
		Vector3 vector4 = Quaternion.AngleAxis(num2 * 57.29578f, sectorB.dir) * vector2;
		if (!CheckAngleOverlap(sectorA, sectorB, leftDirA, rightDirA) && !CheckAngleOverlap(sectorB, sectorA, vector3, vector4))
		{
			return CheckBoundaryIntersection(sectorA, sectorB, leftDirA, rightDirA, vector3, vector4);
		}
		return true;
	}

	private static bool CheckAngleOverlap(SectorRaycastInfo sectorA, SectorRaycastInfo sectorB, Vector3 leftDirA, Vector3 rightDirA)
	{
		if (IsPointInSectorAngle(sectorB.botPos, sectorA.botPos, sectorA.dir, leftDirA, rightDirA, sectorA.angle))
		{
			return true;
		}
		if (IsPointInSectorAngle(sectorB.topPos, sectorA.botPos, sectorA.dir, leftDirA, rightDirA, sectorA.angle))
		{
			return true;
		}
		if (IsPointInSectorAngle((sectorB.botPos + sectorB.topPos) * 0.5f, sectorA.botPos, sectorA.dir, leftDirA, rightDirA, sectorA.angle))
		{
			return true;
		}
		return false;
	}

	private static bool IsPointInSectorAngle(Vector3 point, Vector3 sectorBottom, Vector3 sectorDir, Vector3 leftDir, Vector3 rightDir, float sectorAngle)
	{
		Vector3 vector = point - sectorBottom;
		Vector3 vector2 = vector - Vector3.Dot(vector, sectorDir) * sectorDir;
		if (vector2.magnitude < 0.001f)
		{
			return true;
		}
		float num = Vector3.Angle(vector2, leftDir);
		float num2 = Vector3.Angle(vector2, rightDir);
		if (num <= sectorAngle * 0.5f * 57.29578f)
		{
			return num2 <= sectorAngle * 0.5f * 57.29578f;
		}
		return false;
	}

	private static bool CheckBoundaryIntersection(SectorRaycastInfo sectorA, SectorRaycastInfo sectorB, Vector3 leftDirA, Vector3 rightDirA, Vector3 leftDirB, Vector3 rightDirB)
	{
		Plane plane = new Plane(Vector3.Cross(leftDirA, sectorA.dir).normalized, sectorA.botPos);
		Plane plane2 = new Plane(Vector3.Cross(rightDirA, sectorA.dir).normalized, sectorA.botPos);
		Plane plane3 = new Plane(Vector3.Cross(leftDirB, sectorB.dir).normalized, sectorB.botPos);
		Plane plane4 = new Plane(Vector3.Cross(rightDirB, sectorB.dir).normalized, sectorB.botPos);
		if (!CheckPlaneCylinderIntersection(plane, sectorB) && !CheckPlaneCylinderIntersection(plane2, sectorB) && !CheckPlaneCylinderIntersection(plane3, sectorA))
		{
			return CheckPlaneCylinderIntersection(plane4, sectorA);
		}
		return true;
	}

	private static bool CheckPlaneCylinderIntersection(Plane plane, SectorRaycastInfo sector)
	{
		float distanceToPoint = plane.GetDistanceToPoint(sector.botPos);
		float distanceToPoint2 = plane.GetDistanceToPoint(sector.topPos);
		if (distanceToPoint * distanceToPoint2 <= 0f)
		{
			return true;
		}
		float num = sector.radius * Mathf.Abs(Vector3.Dot(plane.normal, Vector3.Cross(sector.dir, plane.normal).normalized));
		return Mathf.Min(Mathf.Abs(distanceToPoint), Mathf.Abs(distanceToPoint2)) <= num;
	}

	private static bool IntersectCylinders(SectorRaycastInfo sectorA, SectorRaycastInfo sectorB)
	{
		return ShortestDistanceBetweenSegments(sectorA.botPos, sectorA.topPos, sectorB.botPos, sectorB.topPos) <= sectorA.radius + sectorB.radius;
	}

	public static bool IntersectCapsuleCylinder(CapsuleRaycast capsule, Vector3 cylinderBottom, Vector3 cylinderTop, float cylinderRadius)
	{
		_ = (cylinderTop - cylinderBottom).normalized;
		Vector3.Distance(cylinderTop, cylinderBottom);
		Vector3 vector = capsule.point2 - capsule.point1;
		_ = vector.magnitude;
		_ = vector.normalized;
		return ShortestDistanceBetweenSegments(cylinderBottom, cylinderTop, capsule.point1, capsule.point2) <= cylinderRadius + capsule.radius;
	}

	private static float ShortestDistanceBetweenSegments(Vector3 a1, Vector3 a2, Vector3 b1, Vector3 b2)
	{
		Vector3 vector = a2 - a1;
		Vector3 vector2 = b2 - b1;
		Vector3 rhs = a1 - b1;
		float num = Vector3.Dot(vector, vector);
		float num2 = Vector3.Dot(vector, vector2);
		float num3 = Vector3.Dot(vector2, vector2);
		float num4 = Vector3.Dot(vector, rhs);
		float num5 = Vector3.Dot(vector2, rhs);
		float num6 = num * num3 - num2 * num2;
		float value;
		float value2;
		if (num6 < 1E-06f)
		{
			value = 0f;
			value2 = ((num2 > num3) ? (num4 / num2) : (num5 / num3));
		}
		else
		{
			value = (num2 * num5 - num3 * num4) / num6;
			value2 = (num * num5 - num2 * num4) / num6;
		}
		value = Mathf.Clamp01(value);
		value2 = Mathf.Clamp01(value2);
		Vector3 a3 = a1 + value * vector;
		Vector3 b3 = b1 + value2 * vector2;
		return Vector3.Distance(a3, b3);
	}

	private static bool IsCapsuleInSectorAngle(CapsuleRaycast capsule, SectorRaycastInfo sector)
	{
		Vector3 vector = Matrix4x4.Rotate(sector.rot) * Vector3.forward;
		Vector3 vector2 = Quaternion.AngleAxis(0f, sector.dir) * vector;
		float num = sector.angle * 0.5f * 57.29578f;
		Vector3 sectorLeftDir = Quaternion.AngleAxis(0f - num, sector.dir) * vector2;
		Vector3 sectorRightDir = Quaternion.AngleAxis(num, sector.dir) * vector2;
		if (IsPointInSectorAngle(capsule.point1, sector.botPos, sector.dir, vector2, num))
		{
			return true;
		}
		if (IsPointInSectorAngle(capsule.point2, sector.botPos, sector.dir, vector2, num))
		{
			return true;
		}
		return DoesCapsuleIntersectSectorBoundary(capsule, sector, sectorLeftDir, sectorRightDir);
	}

	private static bool IsPointInSectorAngle(Vector3 point, Vector3 sectorBottom, Vector3 sectorDir, Vector3 sectorCenterDir, float halfAngle)
	{
		Vector3 vector = point - sectorBottom;
		Vector3 vector2 = vector - Vector3.Dot(vector, sectorDir) * sectorDir;
		if (vector2.magnitude < 0.001f)
		{
			return true;
		}
		if (Vector3.Angle(vector2, sectorCenterDir) <= halfAngle)
		{
			return true;
		}
		return false;
	}

	private static bool DoesCapsuleIntersectSectorBoundary(CapsuleRaycast capsule, SectorRaycastInfo sector, Vector3 sectorLeftDir, Vector3 sectorRightDir)
	{
		Plane plane = new Plane(Vector3.Cross(sectorLeftDir, sector.dir).normalized, sector.botPos);
		Plane plane2 = new Plane(Vector3.Cross(sectorRightDir, sector.dir).normalized, sector.botPos);
		bool flag = IntersectCapsuleWithPlane(capsule, plane, out var enter, out var _);
		bool flag2 = IntersectCapsuleWithPlane(capsule, plane2, out var enter2, out var _);
		if (flag)
		{
			float num = Vector3.Dot(capsule.point1 + (capsule.point2 - capsule.point1).normalized * enter - sector.botPos, sector.dir);
			if (num >= 0f && num <= Vector3.Distance(sector.topPos, sector.botPos))
			{
				return true;
			}
		}
		if (flag2)
		{
			float num2 = Vector3.Dot(capsule.point1 + (capsule.point2 - capsule.point1).normalized * enter2 - sector.botPos, sector.dir);
			if (num2 >= 0f && num2 <= Vector3.Distance(sector.topPos, sector.botPos))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IntersectCapsuleWithPlane(CapsuleRaycast capsule, Plane plane, out float enter, out float exit)
	{
		enter = 0f;
		exit = 0f;
		Vector3 normalized = (capsule.point2 - capsule.point1).normalized;
		float num = Vector3.Distance(capsule.point2, capsule.point1);
		float num2 = Vector3.Dot(normalized, plane.normal);
		if (Mathf.Abs(num2) < 1E-06f)
		{
			return false;
		}
		float num3 = (0f - plane.GetDistanceToPoint(capsule.point1)) / num2;
		if (num3 >= 0f && num3 <= num)
		{
			enter = num3;
			exit = num3;
			return true;
		}
		return false;
	}

	public static bool IntersectSphereCylinder(SphereRaycast sphere, Vector3 cylinderBottom, Vector3 cylinderTop, float cylinderRadius)
	{
		Vector3 normalized = (cylinderTop - cylinderBottom).normalized;
		float num = Vector3.Distance(cylinderTop, cylinderBottom);
		float num2 = Vector3.Dot(sphere.center - cylinderBottom, normalized);
		Vector3 b = cylinderBottom + normalized * Mathf.Clamp(num2, 0f, num);
		float num3 = Vector3.Distance(sphere.center, b);
		if (num2 < 0f || num2 > num)
		{
			Vector3 b2 = ((num2 < 0f) ? cylinderBottom : cylinderTop);
			if (Vector3.Distance(sphere.center, b2) <= sphere.radius)
			{
				return true;
			}
		}
		return num3 <= cylinderRadius + sphere.radius;
	}

	private static bool IsSphereCompletelyInSectorAngle(SphereRaycast sphere, SectorRaycastInfo sector)
	{
		Vector3 vector = Matrix4x4.Rotate(sector.rot) * Vector3.forward;
		Vector3 to = Quaternion.AngleAxis(0f, sector.dir) * vector;
		float num = sector.angle * 0.5f * 57.29578f;
		Vector3 vector2 = sphere.center - sector.botPos;
		Vector3 vector3 = vector2 - Vector3.Dot(vector2, sector.dir) * sector.dir;
		if (vector3.magnitude < 0.001f)
		{
			return true;
		}
		float num2 = Vector3.Angle(vector3, to);
		float num3 = Mathf.Asin(sphere.radius / vector3.magnitude) * 57.29578f;
		return num2 + num3 <= num;
	}

	private static bool DoesSphereIntersectSectorBoundary(SphereRaycast sphere, SectorRaycastInfo sector)
	{
		Vector3 vector = Matrix4x4.Rotate(sector.rot) * Vector3.forward;
		Vector3 vector2 = Quaternion.AngleAxis(0f, sector.dir) * vector;
		float num = sector.angle * 0.5f * 57.29578f;
		Vector3 lhs = Quaternion.AngleAxis(0f - num, sector.dir) * vector2;
		Vector3 lhs2 = Quaternion.AngleAxis(num, sector.dir) * vector2;
		Plane plane = new Plane(Vector3.Cross(lhs, sector.dir).normalized, sector.botPos);
		Plane plane2 = new Plane(Vector3.Cross(lhs2, sector.dir).normalized, sector.botPos);
		float distanceToPoint = plane.GetDistanceToPoint(sphere.center);
		float distanceToPoint2 = plane2.GetDistanceToPoint(sphere.center);
		if (Mathf.Abs(distanceToPoint) <= sphere.radius || Mathf.Abs(distanceToPoint2) <= sphere.radius)
		{
			float num2 = Vector3.Dot(sphere.center - sector.botPos, sector.dir);
			if (num2 >= 0f)
			{
				return num2 <= Vector3.Distance(sector.topPos, sector.botPos);
			}
			return false;
		}
		return false;
	}

	private static Vector3 ClosestPointOnLineSegment(Vector3 a, Vector3 b, Vector3 point)
	{
		Vector3 vector = b - a;
		float value = Vector3.Dot(point - a, vector) / vector.sqrMagnitude;
		value = Mathf.Clamp01(value);
		return a + value * vector;
	}

	private static Vector3 ClosestPointOnAABB(Vector3 min, Vector3 max, Vector3 point)
	{
		Vector3 result = point;
		result.x = Mathf.Clamp(result.x, min.x, max.x);
		result.y = Mathf.Clamp(result.y, min.y, max.y);
		result.z = Mathf.Clamp(result.z, min.z, max.z);
		return result;
	}

	private static bool IsBoxInSectorAngle(Vector3 vertex, SectorRaycastInfo sector)
	{
		Vector3 vector = vertex - sector.botPos;
		Vector3 dir = sector.dir;
		Vector3 vector2 = vector - Vector3.Dot(vector, sector.dir) * sector.dir;
		if (vector2.magnitude > 0.001f && Vector3.Angle(vector2, dir) <= sector.angle * 0.5f * 57.29578f)
		{
			return true;
		}
		return false;
	}

	private static bool CheckAxis(Vector3 axis, Vector3 aAxisX, Vector3 aAxisY, Vector3 aAxisZ, Vector3 bAxisX, Vector3 bAxisY, Vector3 bAxisZ, Vector3 aHalfExtents, Vector3 bHalfExtents, Vector3 tocenter)
	{
		if (axis.sqrMagnitude < 1E-06f)
		{
			return true;
		}
		axis.Normalize();
		float num = Mathf.Abs(Vector3.Dot(aAxisX, axis)) * aHalfExtents.x + Mathf.Abs(Vector3.Dot(aAxisY, axis)) * aHalfExtents.y + Mathf.Abs(Vector3.Dot(aAxisZ, axis)) * aHalfExtents.z;
		float num2 = Mathf.Abs(Vector3.Dot(bAxisX, axis)) * bHalfExtents.x + Mathf.Abs(Vector3.Dot(bAxisY, axis)) * bHalfExtents.y + Mathf.Abs(Vector3.Dot(bAxisZ, axis)) * bHalfExtents.z;
		return Mathf.Abs(Vector3.Dot(tocenter, axis)) <= num + num2;
	}
}
